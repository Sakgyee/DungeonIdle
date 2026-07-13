using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicEngineeringShield : Equipment
{
    

    private void Start()
    {
        equipmentName = "Magic Engineering Shield";
        setName = "Magic Engineering Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 5; // 방어력
                data.atkDamage -= 1; // 공격력 감소
                break;
            case Rarity.Unique:
                pData.def += 8; // 방어력
                data.atkDamage -= 2; // 공격력 감소
                pData.accuracy += 3; // 명중률
                break;
            case Rarity.Legendary:
                pData.def += 12; // 방어력
                data.atkDamage -= 3; // 공격력 감소
                pData.accuracy += 5; // 명중률
                pData.avoidanceRate += 3; // 회피률
                break;
            case Rarity.Mythic:
                pData.def += 15; // 방어력
                data.atkDamage -= 4; // 공격력 감소
                pData.accuracy += 10; // 명중률
                pData.avoidanceRate += 5; // 회피률
                pData.bossAtk += 10; // 보스 공격력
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
                pData.def -= 5;
                data.atkDamage += 1; // 공격력 원래대로
                break;
            case Rarity.Unique:
                pData.def -= 8;
                data.atkDamage += 2; // 공격력 원래대로
                pData.accuracy -= 3; // 명중률 원래대로
                break;
            case Rarity.Legendary:
                pData.def -= 12;
                data.atkDamage += 3; // 공격력 원래대로
                pData.accuracy -= 5; // 명중률 원래대로
                pData.avoidanceRate -= 3; // 회피률 원래대로
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                data.atkDamage += 4; // 공격력 원래대로
                pData.accuracy -= 10; // 명중률 원래대로
                pData.avoidanceRate -= 5; // 회피률 원래대로
                pData.bossAtk -= 10; // 보스 공격력 원래대로
                break;
        }
    }
}
