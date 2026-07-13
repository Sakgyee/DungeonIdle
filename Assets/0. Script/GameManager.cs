using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    private Player p;

    public SpriteRenderer mbSp;
    public SpriteRenderer bSp;
    public List<Sprite> mbSpriteList = new List<Sprite>();
    public List<Sprite> bSpriteList = new List<Sprite>();

    int stage;
    int spIndex;

    public int savedMoney;
    public int savedItems;
    public int savedHellMoney;
    public int savedRarityMoney;

    private void Start()
    {
        // PlayerPrefs에서 저장된 돈과 아이템 불러오기
        savedMoney = PlayerPrefs.GetInt("TotalMoney", 0);
        savedItems = PlayerPrefs.GetInt("TotalItems", 0);
        savedHellMoney = PlayerPrefs.GetInt("TotalHellMoney", 0);
        savedRarityMoney = PlayerPrefs.GetInt("TotalRarityMoney", 0);
    }
    public void GetMoney(int moneyAmount)
    {
        // 돈 획득 코루틴
        StartCoroutine(CollectMoney(moneyAmount));
    }
    public void GetItems(int itemAmount)
    {
        // 아이템 획득 코루틴
        StartCoroutine(CollectItem(itemAmount));
    }
    public void DecItems(int itemAmount)
    {
        // 아이템 감소 코루틴
        StartCoroutine(CollectItems(itemAmount));
    }
    public void GetHellMoney(int hellMoneyAmount)
    {
        // 지혹재화 획득 코루틴
        StartCoroutine(CollectHellMoney(hellMoneyAmount));
    }
    public void GetRarityMoney(int rarityMoneyAmount)
    {
        // 레어리티재화 획득 코루틴
        StartCoroutine(CollectRarityMoney(rarityMoneyAmount));
    }

    public void GotoHellDungeon(int hellMoney)
    {
        if(savedHellMoney < hellMoney)
        {
            HellDungeon.Instance.NoHellMoney();
        }
        else
        {
            // 현재 헬 재화 총량 감소
            savedHellMoney = savedHellMoney - hellMoney;

            PlayerPrefs.SetInt("TotalHellMoney", savedHellMoney);
            PlayerPrefs.Save();

            UIManager.Instance.UIHellMoney(savedHellMoney);

            SceneManager.LoadScene("Hell Dungeon");
        }
    }
    public void RarityUpgrade(int rarityMoney)
    { 
            // 현재 헬 재화 총량 감소
            savedRarityMoney = savedRarityMoney - rarityMoney;

            PlayerPrefs.SetInt("TotalRarityMoney", savedRarityMoney);
            PlayerPrefs.Save();

            UIManager.Instance.UIRarityMoney(savedRarityMoney);

    }
    IEnumerator CollectMoney(int amount)
    {
        // 현재 돈 총량 증가
        savedMoney += amount;
        PlayerPrefs.SetInt("TotalMoney", savedMoney);
        PlayerPrefs.Save();

        UIManager.Instance.UIMoney(savedMoney);
        yield return 0;
    }
    IEnumerator CollectItem(int amount)
    {
        // 현재 아이템 총량 증가
        savedItems += amount;
        PlayerPrefs.SetInt("TotalItems", savedItems);
        PlayerPrefs.Save();

        UIManager.Instance.UIItems(savedItems);
        yield return 0;
    }
    IEnumerator CollectItems(int amount)
    {
        Debug.Log("현재 아이템 개수 :" + savedItems);
        // 현재 아이템 총량 감소
        savedItems -= amount;
        Debug.Log("감소된 현재 아이템 개수 :" + savedItems);
        PlayerPrefs.SetInt("TotalItems", savedItems);
        PlayerPrefs.Save();

        UIManager.Instance.UIItems(savedItems);
        yield return 0;
    }
    IEnumerator CollectHellMoney(int amount)
    {
        // 현재 헬재화 총량 증가
        savedHellMoney += amount;
        PlayerPrefs.SetInt("TotalHellMoney", savedHellMoney);
        PlayerPrefs.Save();

        UIManager.Instance.UIHellMoney(savedHellMoney);
        yield return 0;
    }
    IEnumerator CollectRarityMoney(int amount)
    {
        // 현재 레어리티재화 총량 증가
        savedRarityMoney += amount;
        PlayerPrefs.SetInt("TotalRarityMoney", savedRarityMoney);
        PlayerPrefs.Save();

        UIManager.Instance.UIRarityMoney(savedRarityMoney);
        yield return 0;
    }
    public Player player
    {
        get 
        {
            if(p == null)
                p = FindAnyObjectByType<Player>();

            return p;
        }
    }
    public void BossStage()
    {
        spIndex = DungeonManager.Instance.currentStage;

        mbSp.sprite = mbSpriteList[spIndex - 1];
        bSp.sprite = bSpriteList[spIndex - 1];
    }

    // 버프 구매
    public bool TrySpendMoney(int amount)
    {
        // 골드가 되면
        if (savedMoney >= amount)
        {
            savedMoney -= amount;
            PlayerPrefs.SetInt("TotalMoney", savedMoney);
            PlayerPrefs.Save();

            UIManager.Instance.UIMoney(savedMoney); // UI 골드 갱신

            return true;
        }
        // 골드가 안되면
        else
        {
            Debug.Log("골드 부족");
            return false;
        }
    }
}
