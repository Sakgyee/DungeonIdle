using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class UIManager : Singleton<UIManager>
{
    // 돈, 아이템 텍스트
    public TMP_Text moneytxt;
    public TMP_Text itemtxt;
    public TMP_Text hellMoneytxt;
    public TMP_Text rarityMoneytxt;

    // GUI게임 오브젝트 리스트
    public List<GameObject> objectsGUI = new List<GameObject>();

    // Scroll 게임 오브젝트 리스트 (WeaponGUI와 EquipGUI의 무기와 악세서리 스크롤 오브젝트)
    public List<GameObject> objectsScroll = new List<GameObject>();

    // 강화GUI 오브젝트
    public GameObject upgrade;
    public GameObject increase;

    // GUI 오브젝트 인덱스 확인
    int idxCheck = -1;

    public RectTransform panel;   // 이동시킬 UI 패널
    public float slideDuration = 0.5f; // 이동에 걸리는 시간 (초)

    private Vector2 hiddenPosition; // 무기, 악세 UI 숨겨진 위치
    private Vector2 hiddenPosition1;  // 강화, 버프, 캐릭터 UI 숨겨진 위치

    private Vector2 shownPosition;  // 보여지는 위치

    void Start()
    {
        // 보여질 위치
        shownPosition = new Vector2(0, 0);

        // 숨겨질 위치는 아래로 화면 밖으로 이동(무기, 악세 UI 위치)
        hiddenPosition = shownPosition + new Vector2(0, -3360);

        // 숨겨질 위치는 아래로 화면 밖으로 이동(무기, 악세 UI 위치)
        hiddenPosition1 = shownPosition + new Vector2(0, -1500);

        // PlayerPrefs에서 저장된 돈과 아이템 불러오기
        int savedMoney = PlayerPrefs.GetInt("TotalMoney", 0);
        int savedItems = PlayerPrefs.GetInt("TotalItems", 0);
        int savedHellMoney = PlayerPrefs.GetInt("TotalHellMoney", 0);
        int savedRarityMoney = PlayerPrefs.GetInt("TotalRarityMoney", 0);


        // UI 초기화
        if (moneytxt != null)
        {
            moneytxt.text = $"{savedMoney}";
        }

        if (itemtxt != null)
        {
            itemtxt.text = $"{savedItems}";
        }
        if (hellMoneytxt != null)
        {
            hellMoneytxt.text = $"{savedHellMoney}";
        }

        if (rarityMoneytxt != null)
        {
            rarityMoneytxt.text = $"{savedRarityMoney}";
        }
        TurnAllOff();
        TurnAllOffScroll();
        increase.SetActive(false);
        
    }

    public void UIMoney(int moneyAmount)
    {
        // 돈 획득 코루틴
        StartCoroutine(CollectMoney(moneyAmount));
    }
    public void UIItems(int itemAmount)
    {
        // 아이템 획득 코루틴
        StartCoroutine(CollectItem(itemAmount));
    }
    public void UIHellMoney(int moneyAmount)
    {
        // 헬 재화 획득 코루틴
        StartCoroutine(CollectHellMoney(moneyAmount));
    }
    public void UIRarityMoney(int itemAmount)
    {
        // 등급 재화 획득 코루틴
        StartCoroutine(CollectRarityMoney(itemAmount));
    }
    IEnumerator CollectMoney(int amount)
    {
        yield return new WaitForSeconds(0.5f);

        // UI 업데이트 (캔버스의 MoneyAmount 텍스트)
        if (moneytxt != null)
        {
            moneytxt.text = $"{amount}";
        }

    }
    IEnumerator CollectItem(int amount)
    {
        yield return new WaitForSeconds(0.5f);


        // UI 업데이트 (캔버스의 ItemAmount 텍스트)
        if (itemtxt != null)
        {
            itemtxt.text = $"{amount}";
        }
    }
    IEnumerator CollectHellMoney(int amount)
    {
        yield return new WaitForSeconds(0.5f);

        // UI 업데이트 (캔버스의 MoneyAmount 텍스트)
        if (hellMoneytxt != null)
        {
            hellMoneytxt.text = $"{amount}";
        }

    }
    IEnumerator CollectRarityMoney(int amount)
    {
        yield return new WaitForSeconds(0.5f);


        // UI 업데이트 (캔버스의 ItemAmount 텍스트)
        if (rarityMoneytxt != null)
        {
            rarityMoneytxt.text = $"{amount}";
        }
    }

    // GUI
    // 모든 GUI오브젝트 끄기
    public void TurnAllOff()
    {
        if (objectsGUI == null) return;

        foreach (GameObject obj in objectsGUI)
        {
            if (obj != null)
            {
                RectTransform rect = obj.GetComponent<RectTransform>();

                if(idxCheck < 2)
                {
                    // 위에서 아래로 내려가기
                    rect.DOAnchorPos(hiddenPosition, slideDuration).SetEase(Ease.OutCubic)
                       .OnComplete(() => {
                           obj.SetActive(false);
                       });
                }
                else
                {
                    // 위에서 아래로 내려가기
                    rect.DOAnchorPos(hiddenPosition1, slideDuration).SetEase(Ease.OutCubic)
                       .OnComplete(() => {
                           obj.SetActive(false);
                       });
                }
            }
        }
    }

    // 특정 인덱스의 GUI오브젝트 켜기
    public void TurnOneOn(int index)
    {
        // 같은 버튼인 경우
        if (idxCheck == index)
        {
            TurnAllOff();
            idxCheck = -1;
            return;
        }
        // 다른 버튼인 경우
        else
        {           
            if (objectsGUI == null || index < 0 || index >= objectsGUI.Count)
            {
                return;
            }
            // 켜져 있는 UI와 다른 UI 버튼을 누른 경우
            if(idxCheck != index && idxCheck != -1)
            {
                GameObject obj1 = objectsGUI[idxCheck];
                RectTransform rect = obj1.GetComponent<RectTransform>();

                if (idxCheck < 2)
                {
                    // 위에서 아래로 내려가기
                    rect.DOAnchorPos(hiddenPosition, slideDuration).SetEase(Ease.OutCubic)
                       .OnComplete(() => {
                           obj1.SetActive(false);
                       });
                }
                else
                {
                    // 위에서 아래로 내려가기
                    rect.DOAnchorPos(hiddenPosition1, slideDuration).SetEase(Ease.OutCubic)
                       .OnComplete(() => {
                           obj1.SetActive(false);
                       });
                }
            }
            GameObject obj = objectsGUI[index];
            if (obj != null)
            {
                for (int i = 0; i < objectsGUI.Count; i++)
                {
                    if (i == index)
                    {
                            obj.SetActive(true);
                            RectTransform rect = obj.GetComponent<RectTransform>();

                        rect
                        .DOAnchorPos(shownPosition, slideDuration)
                        .SetEase(Ease.InCubic)
                        .SetDelay(0.2F);                      
                    }
                }
            }
            idxCheck = index;
        }

        // UpgradeGUI 변수 켜기
        if (UpgradeGUI.Instance != null && UpgradeGUI.Instance.pickItem != null)
        {
            UpgradeGUI.Instance.pickItem.SetActive(true);
        }
    }

    // 모든 SCroll오브젝트 끄기
    public void TurnAllOffScroll()
    {
        if (objectsScroll == null) return;

        foreach (GameObject objs in objectsScroll)
        {
            if (objs != null)
            {
                objs.SetActive(false);
            }
        }
    }

    // 특정 인덱스의 SCroll오브젝트 켜기
    public void TurnOneOnScroll(int index)
    {
        TurnAllOffScroll();

        if (objectsScroll == null || index < 0 || index >= objectsScroll.Count)
        {
            return;
        }

        GameObject objs = objectsScroll[index];
        if (objs != null)
        {
            objs.SetActive(true);
        }
    }

    // 강화
    public void TurnOnOffUpgradeAndIncrease(int index)
    {
        if (index == 0)
        {
            upgrade.SetActive(true);
            increase.SetActive(false);

            // UpgradeGUI 변수 켜기
            UpgradeGUI.Instance.pickItem.SetActive(true);
        }
        else
        {
            upgrade.SetActive(false);
            increase.SetActive(true);
        }
    }
    public void SlideIn()
    {
        objectsGUI[2].SetActive(true);
        // 아래에서 위로 올라오기
        panel.DOAnchorPos(shownPosition, 0.5f).SetEase(Ease.InCubic);
    }

    public void SlideOut()
    {
        // 위에서 아래로 내려가기
        panel.DOAnchorPos(hiddenPosition, 0.5f).SetEase(Ease.OutCubic)
            .OnComplete(() => {
                objectsGUI[2].SetActive(false);
            });
    }
}
