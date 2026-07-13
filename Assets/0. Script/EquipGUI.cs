using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EquipGUI : Singleton<EquipGUI>
{
    // 목걸이, 반지, 방패 아이템 이미지 인덱스 75, 76, 77번은 기본 이미지
    public List<GameObject> imageNRS = new List<GameObject>();

    // 이미지 인덱스
    public int imageIndex;

    // 목걸이, 반지, 방패 아이템 정보 텍스트
    public TMP_Text itemInfoText;
    public TMP_Text itemInfoAbility;
    public TMP_Text itemInfoNameText;

    // 세트 효과 텍스트
    public TMP_Text setItemInfoText;
    public TMP_Text setItemInfoValue;

    // 목걸이, 반지, 방패 아이템 정보 이미지
    public List<GameObject> infoImageNRS = new List<GameObject>();

    // 정보창 오브젝트
    public GameObject infoWindow;

    // 정보창 판넬
    public GameObject infoPanel;

    // 아이템 세트인덱스 저장
    public int necklaceSetIdx;
    public int ringSetIdx;
    public int shieldSetIdx;
    public int setIndex;
    // 아이템 레어리티 저장
    int rarityNecklace;
    int rarityRing;
    int rarityShield;

    // 아이템 레어리티 능력치 곱셈
    int necklaceAbilUP = 1;
    int ringAbilUP = 1;
    int shieldAbilUP = 1;

    // 플레이어에게 보낼 아이템 능력치
    public int avoidanceRateItem;
    public int upgradeProItem;
    public int upgradeDisItem;

    public int goldUpItem;
    public int expUpItem;
    public int materialUpItem;

    public int hpItem;
    public int defItem;
    public int recoveryItem;

    // 레어리티 플레이어프리팹
    int rarityNe;
    int rarityRi;
    int raritySh;

    // 장비 플레이어프리팹
    public int necklaceIdx;
    public int ringIdx;
    public int shieldIdx;

    // 장착창 레어리티 게임 오브젝트 리스트
    public List<GameObject> objectsNecklaceRarity = new List<GameObject>();
    public List<GameObject> objectsRingRarity = new List<GameObject>();
    public List<GameObject> objectsShieldRarity = new List<GameObject>();

    // 정보창 레어리티 게임 오브젝트 리스트
    public List<GameObject> objectsInfoRarity = new List<GameObject>();

    private void Start()
    {
        // 레어리티 불러오기
        rarityNe = PlayerPrefs.GetInt("RarityNecklace", 0);
        rarityRi = PlayerPrefs.GetInt("RarityRing", 0);
        raritySh = PlayerPrefs.GetInt("RarityShield", 0);

        // 장비 인덱스 불러오기
        necklaceIdx = PlayerPrefs.GetInt("NecklaceIndex", -1);
        ringIdx = PlayerPrefs.GetInt("RingIndex", -1);
        shieldIdx = PlayerPrefs.GetInt("ShieldIndex", -1);

        // 장비 세트 인덱스 불러오기
        necklaceSetIdx = PlayerPrefs.GetInt("NecklaceSetIndex", -1);
        ringSetIdx = PlayerPrefs.GetInt("RingSetIndex", -2);
        shieldSetIdx = PlayerPrefs.GetInt("ShieldSetIndex", -3);
        setIndex = PlayerPrefs.GetInt("SetIndex", -1);

        Debug.Log($"목걸이 : {necklaceSetIdx}, 반지 : {ringSetIdx}, 방패 : {shieldSetIdx}");

        // 장비 세트 인덱스 확인
        if (necklaceSetIdx == ringSetIdx && ringSetIdx == shieldSetIdx)
        {
            setIndex = necklaceSetIdx;
            PlayerPrefs.SetInt("SetIndex", setIndex);

            ItemData.Instance.CheckSetBonus(necklaceSetIdx);
        }
        // 세트 효과 초기화
        else
        {
            setItemInfoText.text = "";
            setItemInfoValue.text = "";
            ItemData.Instance.SetItemInfoTextReset();
        }
        // 레어리티 확인 후 레어리티 변경
        for (int i = 0; i < objectsNecklaceRarity.Count; i++)
        {
            if (i == rarityNe)
            {
                objectsNecklaceRarity[i].SetActive(true);
            }
            else
            {
                objectsNecklaceRarity[i].SetActive(false);
            }
        }
        for (int i = 0; i < objectsRingRarity.Count; i++)
        {
            if (i == rarityRi)
            {
                objectsRingRarity[i].SetActive(true);
            }
            else
            {
                objectsRingRarity[i].SetActive(false);
            }
        }
        for (int i = 0; i < objectsShieldRarity.Count; i++)
        {
            if (i == raritySh)
            {
                objectsShieldRarity[i].SetActive(true);
            }
            else
            {
                objectsShieldRarity[i].SetActive(false);
            }
        }
        // 장비 정보 창 이미지 오브젝트 비활성화
        // 이미지 리스트 전체 비활성화
        foreach (GameObject obj in infoImageNRS)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
        // 장비 이미지 리스트 전체 비활성화
        foreach (GameObject obj in imageNRS)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }

        // 장비 인덱스 확인 후 장비 장착
        if (necklaceIdx >= 0)
        {
            ItemData.Instance.FindItemData(necklaceIdx);
            ItemData.Instance.FindItemDataRarity(necklaceIdx);

            imageNRS[necklaceIdx].SetActive(true);
            imageNRS[75].SetActive(false);
        }
        else
        {
            imageNRS[75].SetActive(true);
        }
        if (ringIdx >= 0)
        {
            ItemData.Instance.FindItemData(ringIdx);
            ItemData.Instance.FindItemDataRarity(ringIdx);

            imageNRS[ringIdx].SetActive(true);
            imageNRS[76].SetActive(false);
        }
        else
        {
            imageNRS[76].SetActive(true);
        }
        if (shieldIdx >= 0)
        {
            ItemData.Instance.FindItemData(shieldIdx);
            ItemData.Instance.FindItemDataRarity(shieldIdx);

            imageNRS[shieldIdx].SetActive(true);
            imageNRS[77].SetActive(false);
        }
        else
        {
            imageNRS[77].SetActive(true);
        }
        PlusPlayerAbility();

        // 레어리티 오브젝트 리스트 레어제외 비활성화
        for (int i = 0; i < objectsInfoRarity.Count; i++)
        {
            if (i > 0)
            {
                objectsInfoRarity[i].SetActive(false);
            }
        }
        infoWindow.SetActive(false);
        infoPanel.SetActive(false);
    }
    public void EquipIndex(int index)
    {
        infoWindow.SetActive(true);
        infoPanel.SetActive(true);

        necklaceAbilUP = 1;
        ringAbilUP = 1;
        shieldAbilUP = 1;

        imageIndex = index;

        // 아이템 정보창 레어리티 표시
        objectsInfoRarity[0].SetActive(true);

        // 단일로 찾는 용도
        ItemData.Instance.FindItemData(imageIndex);

        // 인덱스 번호에 맞는 아이템 이미지 정보창에 띄우기
        infoImageNRS[imageIndex].SetActive(true);

        PlayerPrefs.SetInt("NecklaceSetIndex", necklaceSetIdx);
        PlayerPrefs.SetInt("RingSetIndex", ringSetIdx);
        PlayerPrefs.SetInt("ShieldSetIndex", shieldSetIdx);
    }

    // 아이템 정보창에 뜰 정보들(이름, 기능)
    public void ItemInfoText(string name, int abi, int abi1, int abi2)
    {
        itemInfoNameText.text = $"{name}";

        if (imageIndex < 25)
        {
            itemInfoText.text = $"회피율\n강화 확률\n강화 할인\n";
            itemInfoAbility.text = $"{abi * necklaceAbilUP}%\n{abi1 * necklaceAbilUP}%\n{ abi2* necklaceAbilUP}%";
        }
        else if (imageIndex < 50)
        {
            itemInfoText.text = $"골드 획득량\n경험치 획득량\n재료 획득량\n";
            itemInfoAbility.text = $"{abi * ringAbilUP}%\n{abi1 * ringAbilUP}%\n{abi2 * ringAbilUP}%";
        }
        else
        {
            itemInfoText.text = $"체력\n방어력\n체력 회복\n";
            itemInfoAbility.text = $"{abi * shieldAbilUP}%\n{abi1 * shieldAbilUP}%\n{abi2 * shieldAbilUP}%";
        }
    }

    // 아이템 플러스 능력치 플레이어 보냄
    public void PlusPlayerAbility()
    {
        int def = defItem * shieldAbilUP;
        int hp = hpItem * shieldAbilUP;
        int reco = recoveryItem * shieldAbilUP;

        int avoidanceRate = avoidanceRateItem * necklaceAbilUP;
        int upgradePro = upgradeProItem * necklaceAbilUP;
        int upgradeDis = upgradeDisItem * necklaceAbilUP;

        int goldUp = goldUpItem * ringAbilUP;
        int expUp = expUpItem * ringAbilUP; ;
        int materialUp = materialUpItem * ringAbilUP;

        Player.Instance.EquipUpdateStats(def, hp, reco, avoidanceRate, upgradePro, upgradeDis, goldUp, expUp, materialUp);

    }
    // 아이템 마이너스 능력치 플레이어 보냄
    public void MinusPlayerAbility()
    {
        int def = -(defItem * shieldAbilUP);
        int hp = -(hpItem * shieldAbilUP);
        float reco = -(recoveryItem * shieldAbilUP);

        int avoidanceRate = -(avoidanceRateItem * necklaceAbilUP);
        int upgradePro = -(upgradeProItem * necklaceAbilUP);
        int upgradeDis = -(upgradeDisItem * necklaceAbilUP);

        int goldUp = -(goldUpItem * ringAbilUP);
        int expUp = -(expUpItem * ringAbilUP); ;
        int materialUp = -(materialUpItem * ringAbilUP);

        Player.Instance.EquipUpdateStats(def, hp, reco, avoidanceRate, upgradePro, upgradeDis, goldUp, expUp, materialUp);
    }
    // 목걸이, 반지, 실드 장착
    public void ItemInfoImage()
    {
        infoImageNRS[imageIndex].SetActive(false);

        // 인덱스 번호에 맞게 + 이미지 오브젝트 끄기
        if (imageIndex < 25)
        {
            if(necklaceIdx > -1)
            {
                ItemData.Instance.FindItemData(necklaceIdx);
                MinusPlayerAbility();
            }
            for (int i = 0; i < objectsNecklaceRarity.Count; i++)
            {
                if (i == rarityNecklace)
                {
                    objectsNecklaceRarity[i].SetActive(true);
                }
                else
                {
                    objectsNecklaceRarity[i].SetActive(false);
                }
                PlayerPrefs.SetInt("RarityNecklace", rarityNecklace);
            }
            // 장비 인덱스 저장
            necklaceIdx = imageIndex;
            PlayerPrefs.SetInt("NecklaceIndex", necklaceIdx);
            Debug.Log("목걸이인덱스" + imageIndex);
            for (int i = 0; i < 25; i++)
            {
                if(i == necklaceIdx)
                {
                    imageNRS[i].SetActive(true);
                }
                else
                {
                    imageNRS[i].SetActive(false);
                }
            }        
            imageNRS[75].SetActive(false);
        }
        else if (imageIndex < 50)
        {
            if (ringIdx > -1)
            {
                ItemData.Instance.FindItemData(ringIdx);
                MinusPlayerAbility();
            }
            for (int i = 0; i < objectsRingRarity.Count; i++)
            {
                if (i == rarityRing)
                {
                    objectsRingRarity[i].SetActive(true);
                }
                else
                {
                    objectsRingRarity[i].SetActive(false);
                }
                PlayerPrefs.SetInt("RarityRing", rarityRing);
            }
            // 장비 인덱스 저장
            ringIdx = imageIndex;
            PlayerPrefs.SetInt("RingIndex", ringIdx);

            for (int i = 25; i < 50; i++)
            {
                if (i == imageIndex)
                {
                    imageNRS[i].SetActive(true);
                }
                else
                {
                    imageNRS[i].SetActive(false);
                }
            }
            imageNRS[76].SetActive(false);
        }
        else
        {
            if (shieldIdx > -1)
            {
                ItemData.Instance.FindItemData(shieldIdx);
                MinusPlayerAbility();
            }
            for (int i = 0; i < objectsRingRarity.Count; i++)
            {
                if (i == rarityShield)
                {
                    objectsShieldRarity[i].SetActive(true);
                }
                else
                {
                    objectsShieldRarity[i].SetActive(false);
                }
                PlayerPrefs.SetInt("RarityShield", rarityShield);
            }
            // 장비 인덱스 저장
            shieldIdx = imageIndex;
            PlayerPrefs.SetInt("ShieldIndex", shieldIdx);

            for (int i = 50; i < 75; i++)
            {
                if (i == imageIndex)
                {
                    imageNRS[i].SetActive(true);
                }
                else
                {
                    imageNRS[i].SetActive(false);
                }
            }
            imageNRS[77].SetActive(false);
        }

        // 세트 효과 적용
        if (necklaceSetIdx == ringSetIdx && ringSetIdx == shieldSetIdx)
        {
            ItemData.Instance.CheckSetBonus(necklaceSetIdx);
        }
        // 세트 효과 초기화
        else
        {
            setItemInfoText.text = "";
            setItemInfoValue.text = "";
            ItemData.Instance.SetItemInfoTextReset();
            ItemData.Instance.RemoveSetBonus(setIndex);
            setIndex = -1;
            PlayerPrefs.SetInt("SetIndex", setIndex);
        }
        PlusPlayerAbility();
        Debug.Log($"목걸이 : {necklaceSetIdx}, 반지 : {ringSetIdx}, 방패 : {shieldSetIdx}");

        infoWindow.SetActive(false);
        infoPanel.SetActive(false);

    }
    // 목걸이, 반지, 실드 장착 해제
    public void ItemInfoImageClear()
    {
        ItemData.Instance.RemoveSetBonus(setIndex);
        setIndex = -1;
        PlayerPrefs.SetInt("SetIndex", setIndex);

        infoImageNRS[imageIndex].SetActive(false);

        if (imageIndex < 25)
        {
            for (int i = 0; i < 25; i++)
            {
                imageNRS[i].SetActive(false);
            }
            for (int i = 0; i < objectsNecklaceRarity.Count; i++)
            {
                if (i == 0)
                {
                    objectsNecklaceRarity[i].SetActive(true);
                }
                else
                {
                    objectsNecklaceRarity[i].SetActive(false);
                }
            }   
            imageNRS[75].SetActive(true);

            // 레어리티, 장비 인덱스 초기화
            PlayerPrefs.SetInt("RarityNecklace", 0);
            PlayerPrefs.SetInt("NecklaceIndex", -1);
        }
        else if (imageIndex < 50)
        {
            for (int i = 25; i < 50; i++)
            {
                imageNRS[i].SetActive(false);
            }
            for (int i = 0; i < objectsNecklaceRarity.Count; i++)
            {
                if (i == 0)
                {
                    objectsRingRarity[i].SetActive(true);
                }
                else
                {
                    objectsRingRarity[i].SetActive(false);
                }
            }     
            imageNRS[76].SetActive(true);

            // 레어리티, 장비 인덱스 초기화
            PlayerPrefs.SetInt("RarityRing", 0);
            PlayerPrefs.SetInt("RingIndex", -1);
        }
        else
        {
            for (int i = 50; i < 75; i++)
            {
                imageNRS[i].SetActive(false);
            }
            for (int i = 0; i < objectsNecklaceRarity.Count; i++)
            {
                if (i == 0)
                {
                    objectsShieldRarity[i].SetActive(true);
                }
                else
                {
                    objectsShieldRarity[i].SetActive(false);
                }
            }
            imageNRS[77].SetActive(true);

            // 레어리티, 장비 인덱스 초기화
            PlayerPrefs.SetInt("RarityShield", 0);
            PlayerPrefs.SetInt("ShieldIndex", -1);
        }

        // 플레이어 장비 능력치 초기화
        MinusPlayerAbility();

        // 정보창 레어리티 끄기
        foreach (GameObject obj in objectsInfoRarity)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }

        // 세트 효과 초기화
        setItemInfoText.text = "";
        setItemInfoValue.text = "";
        ItemData.Instance.SetItemInfoTextReset();

        infoWindow.SetActive(false);
        infoPanel.SetActive(false);
    }

    // 정보창 끄기
    public void GetOutInfoWindow()
    {
        // 정보창 레어리티 끄기
        foreach (GameObject obj in objectsInfoRarity)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
        infoImageNRS[imageIndex].SetActive(false);
        infoWindow.SetActive(false);
        infoPanel.SetActive(false);
    }

    // 아이템 레어리티
    public void ItemRaritySetting(int rarity)
    {
        // 목걸이
        if (imageIndex < 25)
        {
            rarityNecklace = rarity;
            for (int i = 0; i < objectsInfoRarity.Count; i++)
            {
                if (i == rarityNecklace)
                {
                    // 레어리티에 따른 능력치 변경
                    if (rarityNecklace == 0)
                    {
                        necklaceAbilUP = 1;
                    }
                    else if (rarityNecklace == 1)
                    {
                        necklaceAbilUP = 3;
                    }
                    else if (rarityNecklace == 2)
                    {
                        necklaceAbilUP = 6;
                    }
                    else
                    {
                        necklaceAbilUP = 9;
                    }
                    ItemData.Instance.FindItemData(imageIndex);
                    objectsInfoRarity[i].SetActive(true);
                }
                else
                {
                    objectsInfoRarity[i].SetActive(false);
                }
            }
        }

        // 반지
        else if (imageIndex < 50)
        {
            rarityRing = rarity;
            for (int i = 0; i < objectsInfoRarity.Count; i++)
            {
                if (i == rarityRing)
                {
                    // 레어리티에 따른 능력치 변경
                    if (rarityRing == 0)
                    {
                        ringAbilUP = 1;
                    }
                    else if (rarityRing == 1)
                    {
                        ringAbilUP = 3;
                    }
                    else if (rarityRing == 2)
                    {
                        ringAbilUP = 6;
                    }
                    else
                    {
                        ringAbilUP = 9;
                    }
                    ItemData.Instance.FindItemData(imageIndex);
                    objectsInfoRarity[i].SetActive(true);
                }
                else
                {
                    objectsInfoRarity[i].SetActive(false);
                }
            }
        }

        // 방패
        else
        {
            rarityShield = rarity;
            for (int i = 0; i < objectsInfoRarity.Count; i++)
            {
                if (i == rarityShield)
                {
                    // 레어리티에 따른 능력치 변경
                    if (rarityShield == 0)
                    {
                        shieldAbilUP = 1;
                    }
                    else if (rarityShield == 1)
                    {
                        shieldAbilUP = 3;
                    }
                    else if (rarityShield == 2)
                    {
                        shieldAbilUP = 6;
                    }
                    else
                    {
                        shieldAbilUP = 9;
                    }
                    ItemData.Instance.FindItemData(imageIndex);
                    objectsInfoRarity[i].SetActive(true);
                }
                else
                {
                    objectsInfoRarity[i].SetActive(false);
                }
            }
        }
    }
}
