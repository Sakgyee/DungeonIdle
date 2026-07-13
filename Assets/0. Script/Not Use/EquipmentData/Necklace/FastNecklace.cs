using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Fast Necklace";
        setName = "Fast Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.attackInterval -= data.attackInterval * 0.05f; 
                pData.avoidanceRate += 2; 
                break;
            case Rarity.Unique:
                data.attackInterval -= data.attackInterval * 0.10f; 
                pData.avoidanceRate += 4;
                pData.criPro += 3; 
                break;
            case Rarity.Legendary:
                data.attackInterval -= data.attackInterval * 0.15f; 
                pData.avoidanceRate += 6;
                pData.criPro += 5;
                pData.accuracy += 3;
                break;
            case Rarity.Mythic:
                data.attackInterval -= data.attackInterval * 0.20f; 
                pData.avoidanceRate += 10;
                pData.criPro += 8;
                pData.accuracy += 5;
                pData.recovery += 2; 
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
                data.attackInterval += data.attackInterval * 0.05f;
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Unique:
                data.attackInterval += data.attackInterval * 0.10f;
                pData.avoidanceRate -= 4;
                pData.criPro -= 3;
                break;
            case Rarity.Legendary:
                data.attackInterval += data.attackInterval * 0.15f;
                pData.avoidanceRate -= 6;
                pData.criPro -= 5;
                pData.accuracy -= 3;
                break;
            case Rarity.Mythic:
                data.attackInterval += data.attackInterval * 0.20f;
                pData.avoidanceRate -= 10;
                pData.criPro -= 8;
                pData.accuracy -= 5;
                pData.recovery -= 2;
                break;
        }
    }
}
