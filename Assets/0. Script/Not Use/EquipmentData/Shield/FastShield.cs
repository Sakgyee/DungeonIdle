using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastShield : Equipment
{
    

    private void Start()
    {
        equipmentName = "Fast Shield";
        setName = "Fast Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4;
                data.attackInterval += 2;
                break;
            case Rarity.Unique:
                pData.def += 6;
                data.attackInterval += 4;
                pData.avoidanceRate += 3;
                break;
            case Rarity.Legendary:
                pData.def += 10;
                data.attackInterval += 6;
                pData.avoidanceRate += 5;
                pData.accuracy += 4;
                break;
            case Rarity.Mythic:
                pData.def += 15;
                data.attackInterval += 8;
                pData.avoidanceRate += 10;
                pData.accuracy += 10;
                pData.bossAtk += 10;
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
                pData.def -= 4;
                data.attackInterval -= 2;
                break;
            case Rarity.Unique:
                pData.def -= 6;
                data.attackInterval -= 4;
                pData.avoidanceRate -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 10;
                data.attackInterval -= 6;
                pData.avoidanceRate -= 5;
                pData.accuracy -= 4;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                data.attackInterval -= 8;
                pData.avoidanceRate -= 10;
                pData.accuracy -= 10;
                pData.bossAtk -= 10;
                break;
        }
    }
}
