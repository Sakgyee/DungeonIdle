using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HellRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Hell Ring";
        setName = "Hell Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.atkDamage += 3; // 공격력
                pData.def -= 1; // 방어력 -1
                break;
            case Rarity.Unique:
                data.atkDamage += 5; // 공격력
                pData.def -= 2; // 방어력 -2
                pData.criDamage += 5; // 크리티컬 데미지
                break;
            case Rarity.Legendary:
                data.atkDamage += 8; // 공격력
                pData.def -= 3; // 방어력 -3
                pData.criDamage += 10; // 크리티컬 데미지
                pData.bossAtk += 5; // 보스 공격력
                break;
            case Rarity.Mythic:
                data.atkDamage += 12; // 공격력
                pData.def -= 5; // 방어력 -5
                pData.criDamage += 15; // 크리티컬 데미지
                pData.bossAtk += 10; // 보스 공격력
                pData.recovery -= 3; // 체력 회복 -3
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
                data.atkDamage -= 3;
                pData.def += 1;
                break;
            case Rarity.Unique:
                data.atkDamage -= 5;
                pData.def += 2;
                pData.criDamage -= 5;
                break;
            case Rarity.Legendary:
                data.atkDamage -= 8;
                pData.def += 3;
                pData.criDamage -= 10;
                pData.bossAtk -= 5;
                break;
            case Rarity.Mythic:
                data.atkDamage -= 12;
                pData.def += 5;
                pData.criDamage -= 15;
                pData.bossAtk -= 10;
                pData.recovery += 3;
                break;
        }
    }
}
