using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HellNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Hell Necklace";
        setName = "Hell Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.atkDamage += 4; // 공격력
                pData.def -= 1; // 방어력 -1
                break;
            case Rarity.Unique:
                data.atkDamage += 6; // 공격력
                pData.def -= 2; // 방어력 -2
                pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Legendary:
                data.atkDamage += 10; // 공격력
                pData.def -= 3; // 방어력 -3
                pData.criPro += 5; // 크리티컬 확률
                pData.bossAtk += 5; // 보스 공격력
                break;
            case Rarity.Mythic:
                data.atkDamage += 15; // 공격력
                pData.def -= 5; // 방어력 -5
                pData.criPro += 8; // 크리티컬 확률
                pData.bossAtk += 10; // 보스 공격력
                pData.recovery -= 2; // 체력 회복 -2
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
                data.atkDamage -= 4;
                pData.def += 1;
                break;
            case Rarity.Unique:
                data.atkDamage -= 6;
                pData.def += 2;
                pData.criPro -= 3;
                break;
            case Rarity.Legendary:
                data.atkDamage -= 10;
                pData.def += 3;
                pData.criPro -= 5;
                pData.bossAtk -= 5;
                break;
            case Rarity.Mythic:
                data.atkDamage -= 15;
                pData.def += 5;
                pData.criPro -= 8;
                pData.bossAtk -= 10;
                pData.recovery += 2;
                break;
        }
    }
}
