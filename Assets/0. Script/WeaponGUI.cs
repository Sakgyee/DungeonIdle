using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WeaponGUI : Singleton<WeaponGUI>
{
    public TMP_Text weaponNameText;
    public TMP_Text weaponAbilityNameText;
    public TMP_Text weaponAbilityText;

    // 무기 이미지
    public List<GameObject> weaponImage = new List<GameObject>();

    // 무기 인덱스 저장
    public int weaponIdx;

    private void Start()
    {
        // 무기 인덱스 불러오기
        weaponIdx = PlayerPrefs.GetInt("WeaponIndex", -1);

        if(weaponIdx >= 0)
        {
            ItemData.Instance.FindWeaponData(weaponIdx);
            WeaponInfoImage();
        }

    }

    public void WeaponInfoText(string name, int abi, int abi1, int abi2, int abi3)
    {
        weaponNameText.text = $"{name}";

        weaponAbilityNameText.text = $"공격력\n보스 공격력\n크리티컬 확률 증가\n크리티컬 데미지\n";
        weaponAbilityText.text = $"{abi}%\n{abi1}%\n{abi2}%\n{abi3}%";
    }

    // 무기 이미지 변경
    public void WeaponInfoImage()
    {
        for (int i = 0; i < weaponImage.Count; i++)
        {
            if (i == weaponIdx)
            {
                weaponImage[i].SetActive(true);
            }
            else
            {
                weaponImage[i].SetActive(false);
            }
        }
    }

    // 무기 장착
    public void WeaponIndex(int index)
    {
        weaponIdx = index;
        PlayerPrefs.SetInt("WeaponIndex", weaponIdx);

        WeaponInfoImage();
        // 인덱스로 무기 정보 찾기
        ItemData.Instance.FindWeaponData(index);
    }

    // 무기 장착 해제
    public void WeaponClear()
    {
        // 무기 이미지 해제
        for (int i = 0; i < weaponImage.Count; i++)
        {
                weaponImage[i].SetActive(false);
        }

        // 무기 어빌리티 텍스트 해제
        weaponNameText.text = "";
        weaponAbilityNameText.text = "";
        weaponAbilityText.text = "";

        ItemData.Instance.FindWeaponDataAndCancel(weaponIdx);

        // 무기 인덱스 초기화
        weaponIdx = -1;
        PlayerPrefs.SetInt("WeaponIndex", weaponIdx);
    }
}
