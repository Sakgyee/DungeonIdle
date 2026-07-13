using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class UpgradeGUI : Singleton<UpgradeGUI>
{
    [Header("강화")]
    public Image weaponImage;
    public TMP_Text nameText;
    public TMP_Text valueNum;
    public TMP_Text valueText;
    public TMP_Text upgradeMoney;

    private int currentIdx;

    public GameObject noItemsPanel;

    // 강화 재료 증가 수치
    private int[] materialCosts = { 1000, 2000, 3000, 4000, 5000, 6000, 7000, 9000, 12000, 15000, 20000 };

    // 강화 확률 증가 수치
    private int[] successRates = { 100, 90, 80, 70, 60, 50, 40, 30, 20, 10, 0 };

    [Header("승급")]
    // 승급 재료량
    private int[] rarityMaterialCosts = { 500, 50000, 100000 };

    // 레어리티 순서
    private int[] rarityOrder = { 0, 1, 2, 3 };

    // 장착 장비 표시할 이미지
    public Image necklaceImage;
    public Image ringImage;
    public Image shieldImage;

    // 장착 장비 표시할 이미지(승급 창 안)
    public Image equipImageBefore;
    public Image equipImageAfter;

    public List<Sprite> necklaceSprites;
    public List<Sprite> ringSprites;
    public List<Sprite> shieldSprites;

    // 0: 레어, 1: 유니크, 2: 레전더리, 3: 미스틱
    public List<Sprite> rarityFrames;

    // 장착 장비 프레임 이미지
    public Image necklaceFrameImage;
    public Image ringFrameImage;
    public Image shieldFrameImage;

    // 장착 장비 프레임 이미지(승급 창 안)
    public Image equipFrameImageBefore;
    public Image equipFrameImageAfter;

    private enum EquipType { None, Necklace, Ring, Shield }
    private EquipType currentEquipType = EquipType.None;

    public GameObject pickItem;

    // 최대 등급 창
    public GameObject fullUpgrade;

    public TMP_Text hellUpgradeMoney;
    private void Start()
    {
        pickItem.SetActive(false);
        OpenUpgrade();
        OpenPromote();
    }

    // 강화
    public void OpenUpgrade()
    {
        currentIdx = WeaponGUI.Instance.weaponIdx;
        if (currentIdx < 0) return;

        var weapon = ItemData.Instance.weaponjsonData.weapons[currentIdx];
        weaponImage.sprite = InventoryUI.Instance.weaponSprites[weapon.idx];
        nameText.text = weapon.id;
        valueNum.text = $"+{weapon.upgrade}";
        valueText.text =
    $"{weapon.atkDamage + (weapon.upgrade * 3)}\n" +
    $"{weapon.criPro + (weapon.upgrade * 3)}\n" +
    $"{weapon.criDamage + (weapon.upgrade * 3)}\n" +
    $"{weapon.bossAtk + (weapon.upgrade * 3)}\n";

        int upgradeLevel = weapon.upgrade;
        int materialNeed = materialCosts[upgradeLevel];
        upgradeMoney.text = $"{materialNeed}";
    }

    public void OnClickUpgrade()
    {
        if (currentIdx < 0) return;

        var weapon = ItemData.Instance.weaponjsonData.weapons[currentIdx];

        // 최대 강화 제한
        if (weapon.upgrade >= 10)
        {
            Debug.Log("이미 최대 강화 단계입니다!");
            return;
        }

        int upgradeLevel = weapon.upgrade;
        int materialNeed = materialCosts[upgradeLevel];
        int successRate = successRates[upgradeLevel];

        // 재화 체크
        if (GameManager.Instance.savedItems < materialNeed)
        {
            Debug.Log("재료가 부족합니다!");
            StartCoroutine(NoItems());
            return;
        }

        // 재화 차감
        GameManager.Instance.DecItems(materialNeed);

        // 성공 판정
        int roll = Random.Range(0, 100);
        if (roll < successRate)
        {
            // 성공
            weapon.upgrade++;
            int upgradeLevel2 = weapon.upgrade;
            int materialNeed2 = materialCosts[upgradeLevel2];
            upgradeMoney.text = $"{materialNeed2}";
            Debug.Log($"강화 성공! {weapon.id} → +{weapon.upgrade}");
        }
        else
        {
            // 실패 → 하락
            weapon.upgrade = Mathf.Max(0, weapon.upgrade - 1);
            int upgradeLevel2 = weapon.upgrade;
            int materialNeed2 = materialCosts[upgradeLevel2];
            upgradeMoney.text = $"{materialNeed2}";
            Debug.Log($"강화 실패! {weapon.id} → +{weapon.upgrade} (하락)");
        }

        // UI 갱신
        valueNum.text = $"+{weapon.upgrade}";
        valueText.text =
    $"{weapon.atkDamage +(weapon.upgrade * 3)}\n" +
    $"{weapon.criPro + (weapon.upgrade * 3)}\n" +
    $"{weapon.criDamage + (weapon.upgrade * 3)}\n" +
    $"{weapon.bossAtk + (weapon.upgrade * 3)}\n";

        // 저장
        ItemData.Instance.SaveWeaponJson();
    }

    IEnumerator NoItems()
    {
        noItemsPanel.SetActive(true);
        yield return new WaitForSeconds(1f);
        noItemsPanel.SetActive(false);
    }

    // 승급

    // 장비 이미지 표시
    public void OpenPromote()
    {
        int necklaceIdx = EquipGUI.Instance.necklaceIdx;
        int ringIdx = EquipGUI.Instance.ringIdx;
        int shieldIdx = EquipGUI.Instance.shieldIdx;

        // 목걸이
        if (necklaceIdx >= 0)
        {
            necklaceImage.sprite = necklaceSprites[necklaceIdx];
            UpdateNecklaceRarity();
        }

        // 반지
        if (ringIdx >= 0)
        {
            ringImage.sprite = ringSprites[ringIdx - 25];
            UpdateRingRarity();
        }

        // 방패
        if (shieldIdx >= 0)
        {
            shieldImage.sprite = shieldSprites[shieldIdx - 50];
            UpdateShieldRarity();
        }

    }

    // 목걸이 버튼 클릭
    public void OnClickNecklaceButton()
    {
        pickItem.SetActive(false);

        int necklaceIdx = EquipGUI.Instance.necklaceIdx;

        currentEquipType = EquipType.Necklace;
        EquipGUI.Instance.imageIndex = EquipGUI.Instance.necklaceIdx;

        Debug.Log("목걸이 승급 선택됨");
        equipImageBefore.sprite = necklaceSprites[necklaceIdx];
        equipFrameImageAfter.sprite = necklaceSprites[necklaceIdx];
        OpenPromote();
        UpdateNecklaceRarity();
    }

    // 반지 버튼 클릭
    public void OnClickRingButton()
    {
        pickItem.SetActive(false);

        int ringIdx = EquipGUI.Instance.ringIdx;

        currentEquipType = EquipType.Ring;
        EquipGUI.Instance.imageIndex = EquipGUI.Instance.ringIdx;
        Debug.Log("반지 승급 선택됨");
        equipImageBefore.sprite = ringSprites[ringIdx - 25];
        equipFrameImageAfter.sprite = ringSprites[ringIdx - 25];
        OpenPromote();
        UpdateRingRarity();
    }

    // 방패 버튼 클릭
    public void OnClickShieldButton()
    {
        pickItem.SetActive(false);

        int shieldIdx = EquipGUI.Instance.shieldIdx;

        currentEquipType = EquipType.Shield;
        EquipGUI.Instance.imageIndex = EquipGUI.Instance.shieldIdx;
        Debug.Log("방패 승급 선택됨");
        equipImageBefore.sprite = shieldSprites[shieldIdx - 50];
        equipFrameImageAfter.sprite = shieldSprites[shieldIdx - 50];
        OpenPromote();
        UpdateShieldRarity();
    }
    private void UpdateNecklaceRarity()
    {
        int idx = EquipGUI.Instance.necklaceIdx;
        if (idx < 0) return;

        var item = ItemData.Instance.equipjsonData.equipMent[idx];
        int rarity = Mathf.Clamp(item.rarity, 0, rarityFrames.Count - 1);

        int materialNeed = rarityMaterialCosts[rarity];
        hellUpgradeMoney.text = $"{materialNeed}";

        if (rarity >= 3)
        {
            StartCoroutine(FullUpgrades());
            return;
        }
        necklaceFrameImage.sprite = rarityFrames[rarity];
        equipFrameImageBefore.sprite = rarityFrames[rarity];
        equipFrameImageAfter.sprite = rarityFrames[rarity + 1];
    }

    private void UpdateRingRarity()
    {
        int idx = EquipGUI.Instance.ringIdx;
        if (idx < 0) return;

        var item = ItemData.Instance.equipjsonData.equipMent[idx];
        int rarity = Mathf.Clamp(item.rarity, 0, rarityFrames.Count - 1);

        int materialNeed = rarityMaterialCosts[rarity];
        hellUpgradeMoney.text = $"{materialNeed}";

        if (rarity >= 3)
        {
            StartCoroutine(FullUpgrades());
            return;
        }
        ringFrameImage.sprite = rarityFrames[rarity];
        equipFrameImageBefore.sprite = rarityFrames[rarity];
        equipFrameImageAfter.sprite = rarityFrames[rarity + 1];
    }

    private void UpdateShieldRarity()
    {
        int idx = EquipGUI.Instance.shieldIdx;
        if (idx < 0) return;

        var item = ItemData.Instance.equipjsonData.equipMent[idx];
        int rarity = Mathf.Clamp(item.rarity, 0, rarityFrames.Count - 1);

        int materialNeed = rarityMaterialCosts[rarity];
        hellUpgradeMoney.text = $"{materialNeed}";

        if (rarity >= 3)
        {
            StartCoroutine(FullUpgrades());
            return;
        }
        shieldFrameImage.sprite = rarityFrames[rarity];
        equipFrameImageBefore.sprite = rarityFrames[rarity];
        equipFrameImageAfter.sprite = rarityFrames[rarity + 1];
    }
    IEnumerator FullUpgrades()
    {
        fullUpgrade.SetActive(true);
        yield return new WaitForSeconds(1.0f);
        fullUpgrade.SetActive(false);
    }

    public void OnClickPromote()
    {
        // 선택된 장비 기준으로 승급 처리
        if (currentEquipType == EquipType.None)
        {
            Debug.Log("승급할 장비를 선택하세요!");
            return;
        }

        int currentIdx = -1;
        switch (currentEquipType)
        {
            case EquipType.Necklace:
                currentIdx = EquipGUI.Instance.necklaceIdx;
                break;
            case EquipType.Ring:
                currentIdx = EquipGUI.Instance.ringIdx;
                break;
            case EquipType.Shield:
                currentIdx = EquipGUI.Instance.shieldIdx;
                break;
        }

        if (currentIdx < 0)
        {
            Debug.Log("장비 인덱스가 유효하지 않습니다!");
            return;
        }

        var item = ItemData.Instance.equipjsonData.equipMent[currentIdx];
        int rarity = item.rarity;

        if (rarity >= 3)
        {
            Debug.Log("이미 최고 등급입니다!");
            return;
        }

        int needMaterial = rarityMaterialCosts[rarity];
        if (GameManager.Instance.savedRarityMoney < needMaterial)
        {
            Debug.Log("승급 재료가 부족합니다!");
            StartCoroutine(NoItems());
            return;
        }

        // 재화 차감
        GameManager.Instance.RarityUpgrade(needMaterial);

        // 승급 처리
        item.rarity++;
        ItemData.Instance.SaveEquipJson();

        Debug.Log($"승급 성공! {rarityOrder[rarity]} → {rarityOrder[item.rarity]}");

        // UI 갱신
        switch (currentEquipType)
        {
            case EquipType.Necklace:
                UpdateNecklaceRarity();
                break;
            case EquipType.Ring:
                UpdateRingRarity();
                break;
            case EquipType.Shield:
                UpdateShieldRarity();
                break;
        }
    }
}