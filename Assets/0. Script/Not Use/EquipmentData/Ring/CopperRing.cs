using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CopperRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Copper Ring";
        setName = "Copper Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.atkDamage += 2;
                break;
            case Rarity.Unique:
                data.atkDamage += 4;
                pData.avoidanceRate += 2;
                break;
            case Rarity.Legendary:
                data.atkDamage += 6;
                pData.avoidanceRate += 4;
                pData.criDamage += 5;
                break;
            case Rarity.Mythic:
                data.atkDamage += 8;
                pData.avoidanceRate += 6;
                pData.criDamage += 10;
                pData.bossAtk += 3;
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
                data.atkDamage -= 2;
                break;
            case Rarity.Unique:
                data.atkDamage -= 4;
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Legendary:
                data.atkDamage -= 6;
                pData.avoidanceRate -= 4;
                pData.criDamage -= 5;
                break;
            case Rarity.Mythic:
                data.atkDamage -= 8;
                pData.avoidanceRate -= 6;
                pData.criDamage -= 10;
                pData.bossAtk -= 3;
                break;
        }
    }
}
