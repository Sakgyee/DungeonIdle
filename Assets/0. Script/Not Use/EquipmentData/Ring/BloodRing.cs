using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Blood Ring";
        setName = "Blood Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.atkDamage += 4; // 공격력
                pData.recovery -= 1; // 체력 회복 -1
                break;
            case Rarity.Unique:
                data.atkDamage += 6; // 공격력
                pData.recovery -= 2; // 체력 회복 -2
                pData.criDamage += 5; // 크리티컬 데미지
                break;
            case Rarity.Legendary:
                data.atkDamage += 9; // 공격력
                pData.recovery -= 3; // 체력 회복 -3
                pData.criDamage += 10; // 크리티컬 데미지
                pData.bossAtk += 5; // 보스 공격력
                break;
            case Rarity.Mythic:
                data.atkDamage += 12; // 공격력
                pData.recovery -= 5; // 체력 회복 -5
                pData.criDamage += 15; // 크리티컬 데미지
                pData.bossAtk += 10; // 보스 공격력
                pData.criPro += 3; // 크리티컬 확률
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
                pData.recovery += 1;
                break;
            case Rarity.Unique:
                data.atkDamage -= 6;
                pData.recovery += 2;
                pData.criDamage -= 5;
                break;
            case Rarity.Legendary:
                data.atkDamage -= 9;
                pData.recovery += 3;
                pData.criDamage -= 10;
                pData.bossAtk -= 5;
                break;
            case Rarity.Mythic:
                data.atkDamage -= 12;
                pData.recovery += 5;
                pData.criDamage -= 15;
                pData.bossAtk -= 10;
                pData.criPro -= 3;
                break;
        }
    }
}
