using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodNecklace : Equipment
{
    private void Start()
    {
        equipmentName = "Wood Necklace";
        setName = "Wood Set"; // 세트 이름

        // 초기 등급 설정
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        // 각 등급에 따른 효과 추가
        switch (rarity)
        {
            case Rarity.Rare:
                // 레어 등급 효과
                Player.Instance.pData.def += 2;
                Player.Instance.pData.recovery += 1;
                break;
            case Rarity.Unique:
                // 유니크 등급 효과
                Player.Instance.pData.def += 4;
                Player.Instance.pData.recovery += 2;
                Player.Instance.pData.avoidanceRate += 2;
                break;
            case Rarity.Legendary:
                // 레전 등급 효과
                Player.Instance.pData.def += 6;
                Player.Instance.pData.recovery += 3;
                Player.Instance.pData.avoidanceRate += 4;
                Player.Instance.pData.criPro += 2;
                break;
            case Rarity.Mythic:
                // 신화 등급 효과
                Player.Instance.pData.def += 8;
                Player.Instance.pData.recovery += 5;
                Player.Instance.pData.avoidanceRate += 6;
                Player.Instance.pData.criPro += 5;
                Player.Instance.data.attackInterval += 2;
                break;
        }
    }

    public override void Unequip()
    {
        Debug.Log($"{equipmentName} unequipped.");
        switch (rarity)
        {
            case Rarity.Rare:
                Player.Instance.pData.def -= 2;
                Player.Instance.pData.recovery -= 1;
                break;
            case Rarity.Unique:
                Player.Instance.pData.def -= 4;
                Player.Instance.pData.recovery -= 2;
                Player.Instance.pData.avoidanceRate -= 2;
                break;
            case Rarity.Legendary:
                Player.Instance.pData.def -= 6;
                Player.Instance.pData.recovery -= 3;
                Player.Instance.pData.avoidanceRate -= 4;
                Player.Instance.pData.criPro -= 2;
                break;
            case Rarity.Mythic:
                Player.Instance.pData.def -= 8;
                Player.Instance.pData.recovery -= 5;
                Player.Instance.pData.avoidanceRate -= 6;
                Player.Instance.pData.criPro -= 5;
                Player.Instance.data.attackInterval -= 2;
                break;
        }
    }
}