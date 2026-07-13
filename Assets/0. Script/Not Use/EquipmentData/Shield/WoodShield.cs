using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodShield : Equipment
{
    private void Start()
    {
        equipmentName = "Wood Shield";
        setName = "Wood Set"; // 세트 이름

        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        // 각 등급에 따른 스탯 적용
        switch (rarity)
        {
            case Rarity.Rare:
                Player.Instance.pData.def += 5; // 방어력
                Player.Instance.data.atkDamage -= 1; // 공격력 감소
                break;
            case Rarity.Unique:
                Player.Instance.pData.def += 8;
                Player.Instance.data.atkDamage -= 2;
                Player.Instance.pData.accuracy += 3; // 명중률
                break;
            case Rarity.Legendary:
                Player.Instance.pData.def += 12;
                Player.Instance.data.atkDamage -= 3;
                Player.Instance.pData.accuracy += 5;
                Player.Instance.pData.avoidanceRate += 3; // 회피률
                break;
            case Rarity.Mythic:
                Player.Instance.pData.def += 15;
                Player.Instance.data.atkDamage -= 4;
                Player.Instance.pData.accuracy += 10;
                Player.Instance.pData.avoidanceRate += 5;
                Player.Instance.pData.criDamage += 5; // 크리티컬 데미지
                break;
        }
    }

    public override void Unequip()
    {
        Debug.Log($"{equipmentName} unequipped.");
        // 장비 해제 시 원래 값으로 되돌리기
        switch (rarity)
        {
            case Rarity.Rare:
                Player.Instance.pData.def -= 5;
                Player.Instance.data.atkDamage += 1;
                break;
            case Rarity.Unique:
                Player.Instance.pData.def -= 8;
                Player.Instance.data.atkDamage += 2;
                Player.Instance.pData.accuracy -= 3;
                break;
            case Rarity.Legendary:
                Player.Instance.pData.def -= 12;
                Player.Instance.data.atkDamage += 3;
                Player.Instance.pData.accuracy -= 5;
                Player.Instance.pData.avoidanceRate -= 3;
                break;
            case Rarity.Mythic:
                Player.Instance.pData.def -= 15;
                Player.Instance.data.atkDamage += 4;
                Player.Instance.pData.accuracy -= 10;
                Player.Instance.pData.avoidanceRate -= 5;
                Player.Instance.pData.criDamage -= 5;
                break;
        }
    }
}