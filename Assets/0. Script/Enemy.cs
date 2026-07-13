using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;

public class EnemyData
{
    public int hp; // 체력
    public float atkRange; // 공격범위
    public int atkDamage; // 공격 데미지
    public float attackInterval; // 공격 속도

    public float speed; // 이동 속도
    public int GetHP()
    {
        int stage = DungeonManager.Instance.currentStage;

        hp = (stage * 100) + 30;
        return hp;
    }
    public int GetDamage()
    {
        int stage = DungeonManager.Instance.currentStage;

        atkDamage = (stage * 10);
        return atkDamage;
    }
}

public abstract class Enemy : MonoBehaviour
{
    protected Player player;  // 플레이어 오브젝트의 Transform
    [HideInInspector] public bool isAttacking = false;  // 공격 중 여부
    protected float nextAttackTime = 0f;

    // 드롭 아이템 관련 변수
    public GameObject moneyPrefab;  // 돈 프리팹
    public GameObject itemPrefab;    // 아이템 프리팹

    public int minItemDrop = 10;  // 최소 재료 드롭 
    public int maxItemDrop = 50;  // 최대 재료 드롭
    public int minMoneyDrop = 10;  // 최소 드롭 돈
    public int maxMoneyDrop = 50;  // 최대 드롭 돈

    public UnityEvent onEnemyDeath; // 적 사망 시 호출될 이벤트 추가

    protected EnemyData data = new EnemyData();
    protected PlayerData pData = new PlayerData();

    Vector2 pos;
    public float spawnRadius = 5f;      // 스폰 반경
    protected SpriteAnimation sa;

    [SerializeField] protected List<Sprite> moveSprite;
    [SerializeField] protected List<Sprite> atkSprite;

    private void Awake()
    {
        sa = GetComponent<SpriteAnimation>();

        // onEnemyDeath가 null일 경우 초기화
        if (onEnemyDeath == null)
        {
            onEnemyDeath = new UnityEvent();
        }
    }

    Vector2 GetRandomPositionOutsideCollider(float colliderRadius)
    {
        Vector2 spawnCenter = transform.position;
        float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2);
        float distance = colliderRadius + UnityEngine.Random.Range(1f, 3f);

        float x = spawnCenter.x + Mathf.Cos(angle) * distance;
        float y = spawnCenter.y + Mathf.Sin(angle) * distance;

        return new Vector2(x, y);
    }

    public virtual void Initialized()
    {
        Vector2 randomPosition = GetRandomPositionOutsideCollider(spawnRadius);
        pos = randomPosition;
    }

    protected virtual void Update()
    {
        
        if (player == null)
        {
            player = GameManager.Instance.player;
            return;
        }

        // 플레이어의 위치에 따라 스프라이트 플립 설정
        if (player.transform.position.x < transform.position.x)
        {
            // 플레이어가 왼쪽에 있을 때
            transform.localScale = new Vector3(2, 2, 1);
        }
        else
        {
            // 플레이어가 오른쪽에 있을 때
            transform.localScale = new Vector3(-2, 2, 1);
        }

        float atk = Vector2.Distance(transform.position, player.transform.position);
        float stopDistance = data.atkRange * 2.0f; // 공격거리보다 약간 더 먼 거리에서 멈춤
        if (atk < stopDistance)
        {
            isAttacking = true;
        }
        else
        {
            isAttacking = false;
        }

        // 공격 중이 아닐 때만 이동
        if (!isAttacking && player != null)
        {
            Vector3 direction = (player.transform.position - transform.position).normalized;
            transform.position += direction * data.speed * Time.deltaTime * 0.8f;
        }

        // 공격 로직
        if (isAttacking && Time.time >= nextAttackTime)
        {
            if (!CompareTag("MidBoss") && !CompareTag("Boss"))
            {
                sa.SetSprite(atkSprite, 0.1f);
            }

            Player.Instance.HitEnemy(data.atkDamage);
            nextAttackTime = Time.time + data.attackInterval;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isAttacking = true;
        }
    }

    protected virtual void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isAttacking = false;
        }
    }

    public void EnemyDamage(int damage)
    {
        if(CompareTag("MidBoss") || CompareTag("Boss"))
        {
            int multiplier = (pData.bossAtk <= 0) ? 1 : pData.bossAtk;
            data.hp -= damage * multiplier;
        }
        else
        {
            data.hp -= damage;
        }
        if (data.hp <= 0)
        {
            if(CompareTag("HellMob"))
            {
                onEnemyDeath.Invoke();
            }
            else
            {
                onEnemyDeath.Invoke();
                DropItemsAndMoney();
                ExpUP();
                if (CompareTag("MidBoss"))
                {
                    EnemySpawn.Instance.mB.SetActive(false);
                    EnemySpawn.Instance.StartCoroutine(EnemySpawn.Instance.GoToNextStageAfterDelay(1f));
                }
                else if (CompareTag("Boss"))
                {
                    EnemySpawn.Instance.b.SetActive(false);
                    EnemySpawn.Instance.StartCoroutine(EnemySpawn.Instance.GoToNextStageAfterDelay(1f));
                }
                else
                {
                    EnemyPooling.Instance.Push(this);
                    EnemySpawn.Instance.KillCheck();
                }
            }      
        }
    }
    protected void ExpUP()
    {

    }
    protected void DropItemsAndMoney()
    {
        int randomSelect = Random.Range(0, 2);

        if (randomSelect == 0)
        {
            // 돈 드롭
            if (moneyPrefab != null)
            {
                int stage = DungeonManager.Instance.currentStage;
                int moneyAmount = Random.Range(minMoneyDrop * stage, (maxMoneyDrop + 1) * stage) + pData.goldUp;
                GameObject moneyObject = Instantiate(moneyPrefab, transform.position, Quaternion.identity);
                moneyObject.transform.DOMove(player.transform.position, 2).SetDelay(1);
                Destroy(moneyObject, 2f); // 2초 후 자동 파괴

                // 보스 추가 보상
                if (gameObject.CompareTag("MidBoss"))
                {
                    moneyAmount *= 2;
                    GameManager.Instance.GetHellMoney(moneyAmount);
                }   
                else if (gameObject.CompareTag("Boss"))
                {
                    moneyAmount *= 3;
                    GameManager.Instance.GetHellMoney(moneyAmount);
                }
                else
                {
                    // UIManager로 moneyAmount 값 보내기
                    GameManager.Instance.GetMoney(moneyAmount);
                }

            }
        }
        else
        {
            // 아이템 드롭
            if (itemPrefab != null)
            {
                int stage = DungeonManager.Instance.currentStage;
                int itemAmount = Random.Range(minItemDrop * stage, (maxItemDrop + 1) * stage) + pData.materialUp;
                GameObject itemObject = Instantiate(itemPrefab, transform.position, Quaternion.identity);
                itemObject.transform.DOMove(player.transform.position, 2).SetDelay(1);
                Destroy(itemObject, 2f); // 2초 후 자동 파괴

                // 보스 추가 보상
                if (gameObject.CompareTag("MidBoss"))
                {
                    itemAmount *= 2;
                    GameManager.Instance.GetRarityMoney(itemAmount);
                }
                else if (gameObject.CompareTag("Boss"))
                {
                    itemAmount *= 3;
                    GameManager.Instance.GetRarityMoney(itemAmount);
                }
                else
                {
                    // UIManager로 itemAmount 값 보내기
                    GameManager.Instance.GetItems(itemAmount);
                }

            }
        }
    }
}