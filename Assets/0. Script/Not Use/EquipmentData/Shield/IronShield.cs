using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronShield : Equipment
{
    

    private void Start()
    {
        equipmentName = "Iron Shield";
        setName = "Iron Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 6;
                data.atkDamage -= 1;
                break;
            case Rarity.Unique:
                pData.def += 10;
                data.atkDamage -= 2;
                pData.accuracy += 4;
                break;
            case Rarity.Legendary:
                pData.def += 14;
                data.atkDamage -= 3;
                pData.accuracy += 6;
                pData.avoidanceRate += 3;
                break;
            case Rarity.Mythic:
                pData.def += 18;
                data.atkDamage -= 4;
                pData.accuracy += 10;
                pData.avoidanceRate += 5;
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
                data.atkDamage += 1;
                break;
            case Rarity.Unique:
                pData.def -= 10;
                data.atkDamage += 2;
                pData.accuracy -= 4;
                break;
            case Rarity.Legendary:
                pData.def -= 14;
                data.atkDamage += 3;
                pData.accuracy -= 6;
                pData.avoidanceRate -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 18;
                data.atkDamage += 4;
                pData.accuracy -= 10;
                pData.avoidanceRate -= 5;
                pData.bossAtk -= 10;
                break;
        }
    }
}
