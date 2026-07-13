    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

public class PlayerAttackRange : MonoBehaviour
{
    protected EnemyData data = new EnemyData();
    protected PlayerData pData = new PlayerData();

    public float nextAttackTime = 0f;
    private List<Collider2D> enemiesInRange = new List<Collider2D>();
    private bool isAttacking = false;

    // 이동과 애니메이션을 제어할 컴포넌트 참조
    public FindEnemy findEnemy;
    public Animator ani;
    public GameObject player;

    private int playerDamage;
    //private int playerAttackDamage = 30;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("MidBoss") || other.CompareTag("Boss"))
        {
            enemiesInRange.Add(other);

            // 적과 충돌 시 이동 중지
            if (findEnemy != null)
            {
                findEnemy.enabled = false;
            }

            // 적 사망 시 리스트에서 제거하는 리스너 추가
            Enemy enemyScript = other.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.onEnemyDeath.AddListener(() => RemoveEnemyFromList(other));
            }

            // 적과 충돌 시에만 공격 시작
            if (!isAttacking && enemiesInRange.Count > 0)
            {
                data.atkDamage = 30;
                CalculateDamage(data.atkDamage);
                StartCoroutine(AttackRoutine());
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("MidBoss") || other.CompareTag("Boss"))
        {
            RemoveEnemyFromList(other);

            // 적 충돌에서 벗어날 때 이동과 애니메이션 재개
            if (findEnemy != null)
            {
                findEnemy.enabled = true;
            }
        }
    }

    void RemoveEnemyFromList(Collider2D enemy)
    {
        if (enemiesInRange.Contains(enemy))
        {
            enemiesInRange.Remove(enemy);
        }
    }
    // 크리티컬 확률과 크리티컬 데미지
    public int CalculateDamage(int baseDamage)
    {
         playerDamage = baseDamage;

        if (Random.Range(0f, 100f) < pData.criPro)
        {
            playerDamage = playerDamage * pData.criDamage; // 크리티컬 데미지 적용
            Debug.Log("Critical hit!");
        }

        return playerDamage;
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        while (enemiesInRange.Count > 0)
        {
            // 모든 애니메이션 상태 false로 설정하고 바라보는 방향으로 공격 애니메이션 재생
            if (ani != null)
            {
                // 현재 바라보는 방향에 따라 공격 애니메이션 트리거

                string[] directions = { "Right", "Left", "Up", "Down" };

                foreach (string dir in directions)
                {
                    if(ani.GetBool(dir + "Move"))
                    {
                        ani.SetTrigger(dir + "Attack");
                        break;
                    }
                }
            }

            // 범위 내 모든 적 공격
            for (int i = enemiesInRange.Count - 1; i >= 0; i--)
            {
                Collider2D enemy = enemiesInRange[i];
                if (enemy != null)
                {
                    enemy.GetComponent<Enemy>().EnemyDamage(playerDamage);
                }
                else
                {
                    enemiesInRange.RemoveAt(i); // 리스트에서 제거
                }
            }
            data.attackInterval = 1.0f;
            // 공격 간격 대기
            yield return new WaitForSeconds(data.attackInterval);
        }

        isAttacking = false;
    }

}