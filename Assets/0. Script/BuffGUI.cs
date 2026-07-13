using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BuffGUI : Singleton<BuffGUI>
{
    public int basePrice = 100;
    public float priceMultiplier = 1.15f;
    public int linearAdd = 20;

    public TMP_Text[] levelTexts;    // 레벨
    public TMP_Text[] currentTexts;  // 능력 수치(전)
    public TMP_Text[] nextTexts;     // 능력 수치(후)
    public TMP_Text[] priceTexts;    // 골드

    int playerGold;

    // 각 버프별 강화 레벨 관리
    private Dictionary<string, int> buffLevels = new Dictionary<string, int>();
    // 버프 id 배열 (index 기준)
    private string[] buffIds = { "atk", "def", "hp", "reco", "criPro", "criDam", "bossAtk", "luck", "avoidan" };

    private int baseAtk = 100;      // 기본 공격력
    private int baseDef = 5;        // 기본 방어력
    private int baseHp = 100;       // 기본 체력
    private float baseReco = 5f;       // 기본 체력재생
    private int baseCripro = 5;     // 기본 크리티컬 확률 (%)
    private int baseCriDam = 105;   // 기본 크리티컬 데미지 (%)
    private int baseBossAtk = 100;   // 기본 보스 공격력
    private int baseLuck = 1;       // 기본 행운 (%)
    private int baseAvoidan = 1;    // 기본 회피율 (%)

    private float growthRate = 0.10f; // 성장률 10% (= 0.10)

    private void Start()
    {
        LoadBuffLevels();
        ApplyBuffsToPlayer();

        for (int i = 0; i < buffIds.Length; i++)
        {
            UpdateBuffUI(i, buffIds[i]);
        }
    }

    // 버프 가격 계산
    public int GetCurrentPrice(string buffId)
    {
        int level = GetBuffLevel(buffId);

        if (buffId == "criPro" || buffId == "criDam" || buffId == "bossAtk")
        {
            float price = (basePrice * Mathf.Pow(priceMultiplier, level) + level * linearAdd) * 5;
            return Mathf.FloorToInt(price);
        }
        else if (buffId == "luck" || buffId == "avoidan")
        {
            float price = (basePrice * Mathf.Pow(priceMultiplier, level) + level * linearAdd) * 10;
            return Mathf.FloorToInt(price);
        }
        else
        {
            float price = basePrice * Mathf.Pow(priceMultiplier, level) + level * linearAdd * 2;
            return Mathf.FloorToInt(price);
        }     
    }

    // 버프 구매 시도
    public bool TryPurchase(string buffId)
    {
        int price = GetCurrentPrice(buffId);

        if (GameManager.Instance.TrySpendMoney(price))
        {
            IncreaseBuffLevel(buffId);
            SaveBuffLevels();
            ApplyBuffsToPlayer();
            return true;
        }
        else
        {
            Debug.Log($"{buffId} 구매 실패 - 골드 부족");
            return false;
        }
    }

    // 현재 버프 레벨 확인
    public int GetBuffLevel(string buffId)
    {
        if (!buffLevels.ContainsKey(buffId))
        {
            buffLevels[buffId] = 0;
        }
        return buffLevels[buffId];
    }

    // 버프 레벨 증가
    private void IncreaseBuffLevel(string buffId)
    {
        if (!buffLevels.ContainsKey(buffId))
        {
            buffLevels[buffId] = 0;
        }
        buffLevels[buffId]++;
    }

    // 저장이나 로딩 시를 위한 getter
    public Dictionary<string, int> GetAllBuffLevels()
    {
        return buffLevels;
    }

    // 버프 강화 구매
    public void OnClickBuyBuff(int i)
    {
        playerGold = GameManager.Instance.savedMoney;

        if (i < 0 || i >= buffIds.Length)
        {
            return;
        }

        string buffId = buffIds[i];

        if (TryPurchase(buffId))
        {
            UpdateBuffUI(i, buffId);
        }
        else
        {
            UpdateBuffUI(i, buffId);
        }
    }

    // 공격력 버프 능력치
    public int GetAtkPower(int level)
    {
        float atk = baseAtk * Mathf.Pow(1f + growthRate, level);
        return Mathf.FloorToInt(atk);
    }
    // 방어 버프 능력치
    public int GetDefPower(int level)
    { 
        return baseDef + level;
    }

    // 체력 버프 능력치
    public int GetHpPower(int level)
    {
        float hp = baseHp * Mathf.Pow(1f + growthRate, level);
        return Mathf.FloorToInt(hp);
    }

    // 체력재생 버프 능력치
    public float GetRecoPower(int level)
    {
        float recoGrowthRate = 0.05f; 
        float reco = baseReco * Mathf.Pow(1f + recoGrowthRate, level);
        return reco;
    }

    // 크리티컬 확률 버프 능력치
    public int GetCriproPower(int level)
    {
        return baseCripro + level;
    }

    // 크리티컬 데미지 버프 능력치
    public int GetCriDamPower(int level)
    {
        float criDamGrowthRate = 0.03f;
        float criDam = baseCriDam * Mathf.Pow(1f + criDamGrowthRate, level);
        return Mathf.FloorToInt(criDam);
    }

    // 보스 공격력 버프 능력치
    public int GetBossAtkPower(int level)
    {
        float bossAtk = baseBossAtk * Mathf.Pow(1f + growthRate, level);
        return Mathf.FloorToInt(bossAtk);
    }

    // 행운 버프 능력치
    public int GetLuckPower(int level)
    {
        return baseLuck + level;
    }

    // 회피 버프 능력치
    public int GetAvoidanPower(int level)
    {
        return baseAvoidan + level;
    }

    // buffId에 따라 현재 레벨과 다음 레벨 능력치(버프 수치)를 구하는 함수
    public float GetBuffPower(string buffId, int level)
    {
        switch (buffId)
        {
            case "atk":
                return GetAtkPower(level);
            case "def":
                return GetDefPower(level);
            case "hp":
                return GetHpPower(level);
            case "reco":
                return GetRecoPower(level);
            case "criPro":
                return GetCriproPower(level);
            case "criDam":
                return GetCriDamPower(level);
            case "bossAtk":
                return GetBossAtkPower(level);
            case "luck":
                return GetLuckPower(level);
            case "avoidan":
                return GetAvoidanPower(level);
            default:
                return 0f;
        }
    }

    // UI 갱신 (인덱스 i, 해당 buffId)
    public void UpdateBuffUI(int i, string buffId)
    {
        int level = GetBuffLevel(buffId);
        float currentValue = GetBuffPower(buffId, level);
        float nextValue = GetBuffPower(buffId, level + 1);
        int price = GetCurrentPrice(buffId);

        levelTexts[i].text = $"Lv{level}";

        if (buffId == "reco")
        {
            currentTexts[i].text = $"{currentValue:F1}";
            nextTexts[i].text = $"{nextValue:F1}";
        }
        else
        {
            currentTexts[i].text = $"{Mathf.FloorToInt(currentValue)}";
            nextTexts[i].text = $"{Mathf.FloorToInt(nextValue)}";
        }

        priceTexts[i].text = $"{price}골드";
    }

    // 저장
    public void SaveBuffLevels()
    {
        foreach (var buffId in buffIds)
        {
            int level = GetBuffLevel(buffId);
            PlayerPrefs.SetInt($"BuffLevel_{buffId}", level);
        }
        PlayerPrefs.Save();
    }
    // 불러오기
    public void LoadBuffLevels()
    {
        foreach (var buffId in buffIds)
        {
            int savedLevel = PlayerPrefs.GetInt($"BuffLevel_{buffId}", 0);
            buffLevels[buffId] = savedLevel;
        }
    }
    // 플레이어에게 능력치 전달
    public void ApplyBuffsToPlayer()
    {
        int atk = GetAtkPower(GetBuffLevel("atk"));
        int def = GetDefPower(GetBuffLevel("def"));
        int hp = GetHpPower(GetBuffLevel("hp"));
        float reco = GetRecoPower(GetBuffLevel("reco"));
        int criPro = GetCriproPower(GetBuffLevel("criPro"));
        int criDam = GetCriDamPower(GetBuffLevel("criDam"));
        int bossAtk = GetBossAtkPower(GetBuffLevel("bossAtk"));
        int luckVal = GetLuckPower(GetBuffLevel("luck"));
        int avoid = GetAvoidanPower(GetBuffLevel("avoidan"));

        Player.Instance.BuffUpdateStats(atk, def, hp, reco, criPro, criDam, bossAtk, luckVal, avoid);
    }
}
