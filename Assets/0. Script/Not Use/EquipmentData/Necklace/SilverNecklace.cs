using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SilverNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Silver Necklace";
        setName = "Silver Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 3; 
                data.attackInterval -= data.attackInterval * 0.05f; // 공격속도 +5%
                break;
            case Rarity.Unique:
                pData.def += 5;
                data.attackInterval -= data.attackInterval * 0.10f; // 공격속도 +10%
                pData.avoidanceRate += 2;
                break;
            case Rarity.Legendary:
                pData.def += 7;
                data.attackInterval -= data.attackInterval * 0.15f; // 공격속도 +15%
                pData.avoidanceRate += 5;
                pData.criPro += 3; 
                break;
            case Rarity.Mythic:
                pData.def += 10;
                data.attackInterval -= data.attackInterval * 0.20f; // 공격속도 +20%
                pData.avoidanceRate += 10;
                pData.criPro += 5;
                pData.bossAtk += 5;
                break;
        }
    }

    public override void Unequip()
    {
        Debug.Log($"{equipmentName} unequipped.");
        // 원래 값으로 되돌리기
        switch (rarity)
        {
            case Rarity.Rare:
                pData.def -= 3;
                data.attackInterval += data.attackInterval * 0.05f; // 공격속도 원래대로
                break;
            case Rarity.Unique:
                pData.def -= 5;
                data.attackInterval += data.attackInterval * 0.10f;
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Legendary:
                pData.def -= 7;
                data.attackInterval += data.attackInterval * 0.15f;
                pData.avoidanceRate -= 5;
                pData.criPro -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 10;
                data.attackInterval += data.attackInterval * 0.20f;
                pData.avoidanceRate -= 10;
                pData.criPro -= 5;
                pData.bossAtk -= 5;
                break;
        }
    }
}
