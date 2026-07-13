using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceShield : Equipment
{
    

    private void Start()
    {
        equipmentName = "Ice Shield";
        setName = "Ice Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 5; 
                data.atkDamage -= 1;
                break;
            case Rarity.Unique:
                pData.def += 8;
                data.atkDamage -= 2;
                pData.accuracy += 4;
                break;
            case Rarity.Legendary:
                pData.def += 12;
                data.atkDamage -= 3;
                pData.accuracy += 6;
                pData.avoidanceRate += 3;
                break;
            case Rarity.Mythic:
                pData.def += 15;
                data.atkDamage -= 4;
                pData.accuracy += 10;
                pData.avoidanceRate += 5; 
                pData.bossAtk += 10; 
                pData.recovery += 5;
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
                pData.def -= 5;
                data.atkDamage += 1;
                break;
            case Rarity.Unique:
                pData.def -= 8;
                data.atkDamage += 2;
                pData.accuracy -= 4;
                break;
            case Rarity.Legendary:
                pData.def -= 12;
                data.atkDamage += 3;
                pData.accuracy -= 6;
                pData.avoidanceRate -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                data.atkDamage += 4;
                pData.accuracy -= 10;
                pData.avoidanceRate -= 5;
                pData.bossAtk -= 10;
                pData.recovery -= 5;
                break;
        }
    }
}
