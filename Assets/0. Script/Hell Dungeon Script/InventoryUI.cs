using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InventoryUI : Singleton<InventoryUI>
{
    public TMP_Text itemNameText;

    public GameObject ownedBackGround;
    public GameObject panel;

    public Image itemImageComponent; // itemImage 안의 UI Image 컴포넌트

    [Header("버튼들")]
    public List<ItemButton> equipmentButtons; // 장비 버튼들
    public List<ItemButton> weaponButtons;    // 무기 버튼들


    [Header("아이템/무기 이미지 리스트")]
    public List<Sprite> itemSprites;  // 장비 아이템
    public List<Sprite> weaponSprites; // 무기

    private void Start()
    {
        RefreshAll();
    }
    // JSON 불러온 뒤 실행
    public void RefreshAll()
    {
        for (int i = 0; i < equipmentButtons.Count; i++)
        {
            equipmentButtons[i].Init(i, false);
        }

        for (int i = 0; i < weaponButtons.Count; i++)
        {
            weaponButtons[i].Init(i, true);
        }
    }

    public void ShowItem(ItemData.EquipMentData item)
    {
        ownedBackGround.SetActive(true);
        panel.SetActive(true);
        itemNameText.text = $"[ {item.id} ]";

        // 인덱스 범위 체크 후 이미지 할당
        if (item.idx >= 0 && item.idx < itemSprites.Count)
        {
            itemImageComponent.sprite = itemSprites[item.idx];
        }
        else
        {
            Debug.LogWarning($"아이템 인덱스 {item.idx}가 itemSprites 범위를 벗어남!");
            itemImageComponent.sprite = null;
        }
    }

    public void ShowWeapon(ItemData.WeaponData weapon)
    {
        ownedBackGround.SetActive(true);
        panel.SetActive(true);

        itemNameText.text = weapon.id;

        // 인덱스 범위 체크 후 이미지 할당
        if (weapon.idx >= 0 && weapon.idx < weaponSprites.Count)
        {
            itemImageComponent.sprite = weaponSprites[weapon.idx];
        }
        else
        {
            Debug.LogWarning($"무기 인덱스 {weapon.idx}가 weaponSprites 범위를 벗어남!");
            itemImageComponent.sprite = null;
        }
    }

    public void CheckClick()
    {
        SceneManager.LoadScene("Main");
    }
}