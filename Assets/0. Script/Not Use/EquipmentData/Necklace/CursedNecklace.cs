using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursedNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Cursed Necklace";
        setName = "Cursed Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4; // 방어력
                data.atkDamage += 2; // 공격력
                break;
            case Rarity.Unique:
                pData.def += 6; // 방어력
                data.atkDamage += 4; // 공격력
                pData.recovery -= 1; // 체력 회복 -1
                break;
            case Rarity.Legendary:
                pData.def += 8; // 방어력
                data.atkDamage += 6; // 공격력
                pData.recovery -= 2; // 체력 회복 -2
                pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Mythic:
                pData.def += 12; // 방어력
                data.atkDamage += 10; // 공격력
                pData.recovery -= 3; // 체력 회복 -3
                pData.criPro += 5; // 크리티컬 확률
                pData.bossAtk += 5; // 보스 공격력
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
                data.atkDamage -= 2;
                break;
            case Rarity.Unique:
                pData.def -= 6;
                data.atkDamage -= 4;
                pData.recovery += 1;
                break;
            case Rarity.Legendary:
                pData.def -= 8;
                data.atkDamage -= 6;
                pData.recovery += 2;
                pData.criPro -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 12;
                data.atkDamage -= 10;
                pData.recovery += 3;
                pData.criPro -= 5;
                pData.bossAtk -= 5;
                break;
        }
    }
}
