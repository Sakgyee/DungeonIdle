using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerData
{
    public int def; // 방어력
    public int accuracy; // 명중률
    public float avoidanceRate; // 회피률
    public float recovery; // 체력 회복
    public float criPro; // 크리티컬 확률
    public int criDamage; // 크리티컬 데미지
    public int bossAtk; // 보스 공격력

    public float upgradePro; // 강화 확률
    public float upgradeDis; // 강화 할인
    public int goldUp; // 골드 획득량
    public float expUp; // 경험치 획득량
    public int materialUp; // 재료 획득량

    public int Def()
    {
        int neckdef = 0;
        bool isNeck = false;
        if (isNeck)
        {
            neckdef = 2;
        }
        return def + neckdef;
    }
}
public class Player : Singleton<Player>
{
    [HideInInspector]public EnemyData data = new EnemyData();
    [HideInInspector]public PlayerData pData = new PlayerData();

    private int playerMaxHp = 1000;

    private void Start()
    {
        data.hp = 0;
        pData.def = 0;
        pData.accuracy = 100;
        pData.avoidanceRate = 0f;
        pData.recovery = 0;
        pData.criPro = 0f;
        pData.criDamage = 0;
        pData.bossAtk = 1;

        pData.upgradePro = 0f;
        pData.upgradeDis = 0f;
        pData.goldUp = 0;
        pData.expUp = 0f;
        pData.materialUp = 0;

        data.hp += playerMaxHp;

        StartCoroutine(RecoverHealth());

    }
    
    public void HitEnemy(int damage)
    {
        // 회피
        float randomValue = Random.Range(0f, 100f);
        if (randomValue < pData.avoidanceRate)
        {
            // 회피 했을 경우
        }
        else
        {
            // 방어력으로 적 공격력 감소
            int damageTaken = Mathf.Max(0, damage - pData.def);
            data.hp -= damageTaken;
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("-------------------------------");
            Debug.Log("공격력 : " + data.atkDamage);
            Debug.Log("체력 : " + data.hp);
            Debug.Log("방어력 : " + pData.def);
            Debug.Log("체력 재생 : " + pData.recovery);

            Debug.Log("크리티컬 확률 : " + pData.criPro);
            Debug.Log("크리티컬 데미지 : " + pData.criDamage);
            Debug.Log("보스 공격력 : " + pData.bossAtk);

            Debug.Log("강화 확률 : " + pData.upgradePro);
            Debug.Log("강화 할인 : " + pData.upgradeDis);
            Debug.Log("골드 추가 : " + pData.goldUp);
            Debug.Log("경험치 추가 : " + pData.expUp);
            Debug.Log("재료 추가 : " + pData.materialUp);
        }

        if (data.hp <= 0)
        {
            this.gameObject.SetActive(false);
            DungeonManager.Instance.GoToBackStage();
            Start();
            this.gameObject.SetActive(true);
        }
    }
    private IEnumerator RecoverHealth()
    {
        while (true)
        {
            Heal();
            yield return new WaitForSeconds(5f); // 5초마다 회복
        }
    }
    // 체력 회복
    private void Heal()
    {
        // 회복량이 0보다 클 때만 회복
        if (pData.recovery > 0)
        {
            data.hp += Mathf.FloorToInt(pData.recovery);
            data.hp = Mathf.Min(data.hp, playerMaxHp); // 최대 체력 제한
        }
    }

    // 플레이어 무기 스텟 추가
    public void WeaponUpdateStats(int atk, int bossAtk, int criPro, int criDam)
    {
        Debug.Log("무기 스텟 확인");
        data.atkDamage = data.atkDamage + atk;
        pData.criPro = pData.criPro + criPro;
        pData.criDamage = pData.criDamage + criDam;
        pData.bossAtk = pData.bossAtk + bossAtk;
    }

    // 플레이어 장비 스텟 추가
    public void EquipUpdateStats(
        int def, int hp, float reco, int avoidanceRate, int upgradePro,
        int upgradeDis, int goldUp, int expUp, int materialUp)
    {
        Debug.Log("장비 스텟 확인");
        pData.def = pData.def + def; 
        data.hp = data.hp + hp;
        pData.recovery = pData.recovery + reco;

        pData.avoidanceRate = pData.avoidanceRate + avoidanceRate;
        pData.upgradePro = pData.upgradePro + upgradePro;
        pData.upgradeDis = pData.upgradeDis + upgradeDis;

        pData.goldUp = pData.goldUp + goldUp;
        pData.expUp = pData.expUp + expUp;
        pData.materialUp = pData.materialUp + materialUp;
    }
    // 플레이어 장비 세트 스텟 추가
    public void EquipSetUpdateStats(
        int atk, int def, float reco, int avoidanceRate, int accura,int criPro,
        int criDam,int bossAtk, int goldUp, int expUp, int materialUp)
    {
        Debug.Log("장비세트 스텟 확인");
        data.atkDamage = data.atkDamage + atk;
        pData.def = pData.def + def;
        pData.recovery = pData.recovery + reco;
        pData.avoidanceRate = pData.avoidanceRate + avoidanceRate;
        pData.accuracy = pData.accuracy + accura;
        pData.criPro = pData.criPro + criPro;
        pData.criDamage = pData.criDamage + criDam;
        pData.bossAtk = pData.bossAtk + bossAtk;
        pData.goldUp = pData.goldUp + goldUp;
        pData.expUp = pData.expUp + expUp;
        pData.materialUp = pData.materialUp + materialUp;
    }
    // 플레이어 버프 스텟 추가
    public void BuffUpdateStats(
        int atk, int def, int hp, float reco, int criPro, int criDam,
        int bossAtk, int luckVal, int avoid)
    {
        Debug.Log("버프 스텟 확인");
        data.atkDamage = data.atkDamage + atk;
        pData.def = pData.def + def;
        data.hp = data.hp + hp;
        pData.recovery = pData.recovery + reco;
        pData.criPro = pData.criPro + criPro;
        pData.criDamage = pData.criDamage + criDam;
        pData.bossAtk = pData.bossAtk + bossAtk;
        pData.avoidanceRate = pData.avoidanceRate + avoid;

        pData.upgradePro = pData.upgradePro + luckVal / 10;
        pData.upgradeDis = pData.upgradeDis + luckVal / 10;
        pData.goldUp = pData.goldUp + luckVal;
        pData.expUp = pData.expUp + luckVal;
        pData.materialUp = pData.materialUp + luckVal;
    }
}
