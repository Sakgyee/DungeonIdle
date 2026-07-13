using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodNecklace : Equipment
{
    private void Start()
    {
        equipmentName = "Blood Necklace";
        setName = "Blood Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.atkDamage += 5; // 공격력
                pData.recovery -= 1; // 체력 회복 -1
                break;
            case Rarity.Unique:
                data.atkDamage += 8; // 공격력
                pData.recovery -= 2; // 체력 회복 -2
                pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Legendary:
                data.atkDamage += 12; // 공격력
                pData.recovery -= 3; // 체력 회복 -3
                pData.criPro += 5; // 크리티컬 확률
                pData.recovery -= 1; // 체력 회복 추가 -1
                break;
            case Rarity.Mythic:
                data.atkDamage += 15; // 공격력
                pData.recovery -= 5; // 체력 회복 -5
                pData.criPro += 8; // 크리티컬 확률
                pData.bossAtk += 10; // 보스 공격력
                pData.criDamage += 5; // 크리티컬 데미지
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
                data.atkDamage -= 5;
                pData.recovery += 1;
                break;
            case Rarity.Unique:
                data.atkDamage -= 8;
                pData.recovery += 2;
                pData.criPro -= 3;
                break;
            case Rarity.Legendary:
                data.atkDamage -= 12;
                pData.recovery += 3;
                pData.criPro -= 5;
                pData.recovery += 1;
                break;
            case Rarity.Mythic:
                data.atkDamage -= 15;
                pData.recovery += 5;
                pData.criPro -= 8;
                pData.bossAtk -= 10;
                pData.criDamage -= 5;
                break;
        }
    }
}
