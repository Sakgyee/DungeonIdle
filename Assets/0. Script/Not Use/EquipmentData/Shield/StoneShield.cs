using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoneShield : Equipment
{
    

    private void Start()
    {
        equipmentName = "Stone Shield";
        setName = "Stone Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4; // 방어력
                data.atkDamage -= 1; // 공격력 감소
                break;
            case Rarity.Unique:
                pData.def += 6;
                data.atkDamage -= 2;
                pData.avoidanceRate += 3; // 회피률
                break;
            case Rarity.Legendary:
                pData.def += 10;
                data.atkDamage -= 3;
                pData.avoidanceRate += 5;
                pData.bossAtk += 2; // 보스 공격력
                break;
            case Rarity.Mythic:
                pData.def += 12;
                data.atkDamage -= 4;
                pData.avoidanceRate += 10;
                pData.bossAtk += 5;
                pData.criPro += 4; // 크리티컬 확률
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
                data.atkDamage += 1;
                break;
            case Rarity.Unique:
                pData.def -= 6;
                data.atkDamage += 2;
                pData.avoidanceRate -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 10;
                data.atkDamage += 3;
                pData.avoidanceRate -= 5;
                pData.bossAtk -= 2;
                break;
            case Rarity.Mythic:
                pData.def -= 12;
                data.atkDamage += 4;
                pData.avoidanceRate -= 10;
                pData.bossAtk -= 5;
                pData.criPro -= 4;
                break;
        }
    }
}
