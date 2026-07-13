using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyType
{
    Air,
    Ball,
    Bat,
    MBoss,
    Boss
}

public class EnemySpawn : Singleton<EnemySpawn>
{
    public int enemyCount = 10;         // 한 번에 스폰할 적의 수
    public int maxTotalEnemies = 30;    // 최대 적 수
    public float spawnRadius = 3f;      // 스폰 반경
    public float spawnInterval = 4f;    // 스폰 간격 (초)
    public int currentLevel = 1;        // 현재 레벨
    public int spawnCountThisStage = 0; // 현재 스테이지에서 스폰된 적 수
    public int currentEnemyCount = 0;   // 현재 활성화된 적 수
    private bool isSpawning = true;      // 스폰 중 여부
    public int killedMobs = 0;           // 처치한 적 수
    public int currentGroupKilled = 0;   // 현재 그룹에서 처치한 적 수
    public bool midBossSpawned = false;  // 중간 보스가 스폰되었는지 여부
    public bool bossSpawned = false;     // 보스가 스폰되었는지 여부

    public ParticleSystem portal; // 보스 포탈 이펙트

    [HideInInspector] public EnemyType spawnType;

    public GameObject mB; // 중간 보스 
    public GameObject b;   // 보스 
    public void Start()
    {
        // 스폰 코루틴 시작
        StartCoroutine(SpawnEnemiesRoutine());
    }

    IEnumerator SpawnEnemiesRoutine()
    {
        while (isSpawning)
        {
            if (currentGroupKilled == 0)
            {
                SpawnEnemies();
                yield return new WaitForSeconds(spawnInterval);
            }
            // 현재 그룹에서 처치한 적 수가 적의 수보다 많다면
            else if (currentGroupKilled >= enemyCount)
            {
                SpawnEnemies();
                currentGroupKilled = 0; // 현재 그룹 처치 수 초기화
                yield return new WaitForSeconds(spawnInterval);
            }
            yield return null; // 다음 프레임까지 대기
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    public void SpawnEnemies()
    {
        // 현재 스테이지에서 스폰된 적 수가 3 이상이면 종료
        if (spawnCountThisStage >= 3)
            return;

        // 적 스폰
        if (spawnCountThisStage < 3)
        {
            int enemiesToSpawn = Mathf.Min(enemyCount, maxTotalEnemies - currentEnemyCount);
            if (enemiesToSpawn <= 0)
                return;

            for (int i = 0; i < enemiesToSpawn; i++)
            {
                if (DungeonManager.Instance.currentStage == 1)
                {
                    Spawn(EnemyType.Bat);
                }
                if (DungeonManager.Instance.currentStage == 2)
                {
                    Spawn(EnemyType.Ball);
                }
                if (DungeonManager.Instance.currentStage == 3)
                {
                    Spawn(EnemyType.Air);
                }
            }
            spawnCountThisStage++; // 스폰 카운트 증가
        }
    }

    public void Spawn(EnemyType type)
    {
        // 스폰할 적 타입 설정
        spawnType = type;
        EnemyPooling.Instance.Pop(type);

        currentEnemyCount++;
    }

    public void KillCheck()
    {
        killedMobs++;
        DecrementEnemyCount();
        currentGroupKilled++;

        // 최대 적 수에 도달하고 현재 적 수가 0이면
        if (killedMobs >= maxTotalEnemies && currentEnemyCount <= 0)
        {
            // 5레벨에서 중간 보스 스폰
            if (DungeonManager.Instance.currentLevel == 5 && !midBossSpawned)
            {
                StopAllCoroutines(); // 모든 코루틴 중지                      
                StopSpawning();
                GameManager.Instance.BossStage();
                // 중간 보스 포탈 스폰
                Vector2 spawnPosition = GetRandomPositionOutsideCollider(spawnRadius);
                StartCoroutine(SpawnMidBossPortal(spawnPosition));
            }
            // 10레벨에서 보스 스폰
            else if (DungeonManager.Instance.currentLevel == 10 && !bossSpawned)
            {
                GameManager.Instance.BossStage();
                EnemyPooling.Instance.Clear();
                StopAllCoroutines(); // 모든 코루틴 중지
                StopSpawning();
                // 보스 포탈 스폰
                Vector2 spawnPosition = GetRandomPositionOutsideCollider(spawnRadius);
                StartCoroutine(SpawnBossPortal(spawnPosition));
            }
            // 일반 스테이지인 경우
            else if (DungeonManager.Instance.currentLevel != 5 && DungeonManager.Instance.currentLevel != 10)
            {
                StopAllCoroutines(); // 모든 코루틴 중지
                isSpawning = false;   // 스폰 중지
                StartCoroutine(GoToNextStageAfterDelay(1f)); // 1초 후 다음 스테이지로 이동
            }
        }
    }

    // 중간 보스 포탈 스폰
    IEnumerator SpawnMidBossPortal(Vector2 position)
    {
        // 포탈 위치 설정
        portal.transform.position = position;
        // 포탈 이펙트 재생
        portal.Play();
        yield return new WaitForSeconds(2f);
        // 포탈 이펙트 중지
        portal.Stop();
        // 중간 보스 스폰
        mB.transform.position = position;
        mB.SetActive(true);
        midBossSpawned = true;
    }

    IEnumerator SpawnBossPortal(Vector2 position)
    {
        portal.transform.position = position;
        portal.Play();
        yield return new WaitForSeconds(2f);
        portal.Stop();
        b.transform.position = position;
        b.SetActive(true);
        bossSpawned = true;
    }

    // 다음 스테이지로 이동
    public IEnumerator GoToNextStageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        DungeonManager.Instance.GoToNextStage();
        ResetSpawn(); // 스폰 초기화
    }

    // 스폰 초기화
    public void ResetSpawn()
    {
        isSpawning = true;
        midBossSpawned = false;
        bossSpawned = false;
        currentEnemyCount = 0;
        killedMobs = 0;         // 처치한 적 수 초기화
        currentGroupKilled = 0;
        spawnCountThisStage = 0; // 스폰 카운트 초기화
        StartCoroutine(SpawnEnemiesRoutine()); // 적 스폰 시작
    }

    void DecrementEnemyCount()
    {
        // currentEnemyCount가 0보다 작아지지 않도록 설정
        currentEnemyCount = Mathf.Max(0, currentEnemyCount - 1);
    }

    public Vector2 GetRandomPositionOutsideCollider(float colliderRadius)
    {
        Vector2 spawnCenter = transform.position;
        float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2);
        float distance = colliderRadius + UnityEngine.Random.Range(1f, 3f);

        float x = spawnCenter.x + Mathf.Cos(angle) * distance;
        float y = spawnCenter.y + Mathf.Sin(angle) * distance;

        return new Vector2(x, y);
    }
// 스폰 범위 확인용 함수
    void OnDrawGizmosSelected()

    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}