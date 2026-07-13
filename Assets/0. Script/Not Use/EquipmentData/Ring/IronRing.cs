using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Iron Ring";
        setName = "Iron Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 3;
                data.atkDamage += 2;
                break;
            case Rarity.Unique:
                pData.def += 5;
                data.atkDamage += 5;
                pData.avoidanceRate += 2;
                break;
            case Rarity.Legendary:
                pData.def += 7;
                data.atkDamage += 8;
                pData.avoidanceRate += 5;
                pData.criDamage += 5;
                break;
            case Rarity.Mythic:
                pData.def += 10;
                data.atkDamage += 12;
                pData.avoidanceRate += 10;
                pData.criDamage += 10;
                pData.bossAtk += 7;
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
                data.atkDamage -= 2;
                break;
            case Rarity.Unique:
                pData.def -= 5;
                data.atkDamage -= 5;
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Legendary:
                pData.def -= 7;
                data.atkDamage -= 8;
                pData.avoidanceRate -= 5;
                pData.criDamage -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 10;
                data.atkDamage -= 12;
                pData.avoidanceRate -= 10;
                pData.criDamage -= 10;
                pData.bossAtk -= 7;
                break;
        }
    }
}
