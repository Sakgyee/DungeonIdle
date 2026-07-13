using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Fast Ring";
        setName = "Fast Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.attackInterval -= data.attackInterval * 0.03f;
                pData.avoidanceRate += 2; 
                break;
            case Rarity.Unique:
                data.attackInterval -= data.attackInterval * 0.06f;
                pData.avoidanceRate += 4;
                pData.criDamage += 5;
                break;
            case Rarity.Legendary:
                data.attackInterval -= data.attackInterval * 0.10f;
                pData.avoidanceRate += 6;
                pData.criDamage += 10;
                pData.accuracy += 5; 
                break;
            case Rarity.Mythic:
                data.attackInterval -= data.attackInterval * 0.15f; 
                pData.avoidanceRate += 10;
                pData.criDamage += 15;
                pData.accuracy += 10;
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
                data.attackInterval += data.attackInterval * 0.03f; // 공격속도 원래대로
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Unique:
                data.attackInterval += data.attackInterval * 0.06f;
                pData.avoidanceRate -= 4;
                pData.criDamage -= 5;
                break;
            case Rarity.Legendary:
                data.attackInterval += data.attackInterval * 0.10f;
                pData.avoidanceRate -= 6;
                pData.criDamage -= 10;
                pData.accuracy -= 5;
                break;
            case Rarity.Mythic:
                data.attackInterval += data.attackInterval * 0.15f;
                pData.avoidanceRate -= 10;
                pData.criDamage -= 15;
                pData.accuracy -= 10;
                pData.bossAtk -= 5;
                break;
        }
    }
}
