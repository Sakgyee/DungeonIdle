using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoneNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Stone Necklace";
        setName = "Stone Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 3; // 방어력
                data.atkDamage += 2; // 공격력
                break;
            case Rarity.Unique:
                pData.def += 5;
                data.atkDamage += 4;
                pData.recovery += 1; // 체력 회복
                break;
            case Rarity.Legendary:
                pData.def += 7;
                data.atkDamage += 6;
                pData.recovery += 2;
                pData.accuracy += 3; // 명중률
                break;
            case Rarity.Mythic:
                pData.def += 10;
                data.atkDamage += 10;
                pData.recovery += 5;
                pData.accuracy += 5;
                pData.avoidanceRate += 2; // 회피률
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
                data.atkDamage -= 4;
                pData.recovery -= 1;
                break;
            case Rarity.Legendary:
                pData.def -= 7;
                data.atkDamage -= 6;
                pData.recovery -= 2;
                pData.accuracy -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 10;
                data.atkDamage -= 10;
                pData.recovery -= 5;
                pData.accuracy -= 5;
                pData.avoidanceRate -= 2;
                break;
        }
    }
}
