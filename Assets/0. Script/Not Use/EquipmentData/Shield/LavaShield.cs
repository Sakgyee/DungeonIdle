using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaShield : Equipment
{
    

    private void Start()
    {
        equipmentName = "Lava Shield";
        setName = "Lava Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 6; 
                pData.bossAtk += 2;
                break;
            case Rarity.Unique:
                pData.def += 9;
                pData.avoidanceRate += 2; 
                pData.bossAtk += 3; 
                break;
            case Rarity.Legendary:
                pData.def += 12;
                pData.avoidanceRate += 4;
                pData.accuracy += 3; 
                pData.bossAtk += 5;
                break;
            case Rarity.Mythic:
                pData.def += 15;
                pData.avoidanceRate += 6;
                pData.accuracy += 5; 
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
                pData.def -= 6;
                pData.bossAtk -= 2;
                break;
            case Rarity.Unique:
                pData.def -= 9;
                pData.avoidanceRate -= 2;
                pData.bossAtk -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 12;
                pData.avoidanceRate -= 4;
                pData.accuracy -= 3;
                pData.bossAtk -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                pData.avoidanceRate -= 6;
                pData.accuracy -= 5;
                pData.bossAtk -= 10;
                break;
        }
    }
}
