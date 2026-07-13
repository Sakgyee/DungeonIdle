using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnchangeableRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Unchangeable Ring";
        setName = "Unchangeable Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 3; // 방어력
                data.atkDamage += 1; // 공격력
                break;
            case Rarity.Unique:
                pData.def += 5; // 방어력
                data.atkDamage += 3; // 공격력
                pData.criDamage += 5; // 크리티컬 데미지
                break;
            case Rarity.Legendary:
                pData.def += 8; // 방어력
                data.atkDamage += 5; // 공격력
                pData.criDamage += 10; // 크리티컬 데미지
                pData.recovery += 1; // 체력 회복
                break;
            case Rarity.Mythic:
                pData.def += 10; // 방어력
                data.atkDamage += 8; // 공격력
                pData.criDamage += 15; // 크리티컬 데미지
                pData.recovery += 2; // 체력 회복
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
                pData.def -= 3;
                data.atkDamage -= 1;
                break;
            case Rarity.Unique:
                pData.def -= 5;
                data.atkDamage -= 3;
                pData.criDamage -= 5;
                break;
            case Rarity.Legendary:
                pData.def -= 8;
                data.atkDamage -= 5;
                pData.criDamage -= 10;
                pData.recovery -= 1;
                break;
            case Rarity.Mythic:
                pData.def -= 10;
                data.atkDamage -= 8;
                pData.criDamage -= 15;
                pData.recovery -= 2;
                pData.bossAtk -= 5;
                break;
        }
    }
}
