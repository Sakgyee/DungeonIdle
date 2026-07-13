using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodRing : Equipment
{
    private void Start()
    {
        equipmentName = "Wood Ring";
        setName = "Wood Set"; // 세트 이름

        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        // 각 등급에 따른 스탯 적용
        switch (rarity)
        {
            case Rarity.Rare:
                Player.Instance.pData.def += 1; // 방어력
                Player.Instance.data.atkDamage += 3; // 공격력
                break;
            case Rarity.Unique:
                Player.Instance.pData.def += 2;
                Player.Instance.data.atkDamage += 6;
                Player.Instance.pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Legendary:
                Player.Instance.pData.def += 3;
                Player.Instance.data.atkDamage += 9;
                Player.Instance.pData.criPro += 5;
                Player.Instance.pData.bossAtk += 2; // 보스 공격력
                break;
            case Rarity.Mythic:
                Player.Instance.pData.def += 5;
                Player.Instance.data.atkDamage += 12;
                Player.Instance.pData.criPro += 8;
                Player.Instance.pData.bossAtk += 5;
                Player.Instance.pData.recovery += 1; // 체력 회복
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
                Player.Instance.pData.def -= 1;
                Player.Instance.data.atkDamage -= 3;
                break;
            case Rarity.Unique:
                Player.Instance.pData.def -= 2;
                Player.Instance.data.atkDamage -= 6;
                Player.Instance.pData.criPro -= 3;
                break;
            case Rarity.Legendary:
                Player.Instance.pData.def -= 3;
                Player.Instance.data.atkDamage -= 9;
                Player.Instance.pData.criPro -= 5;
                Player.Instance.pData.bossAtk -= 2;
                break;
            case Rarity.Mythic:
                Player.Instance.pData.def -= 5;
                Player.Instance.data.atkDamage -= 12;
                Player.Instance.pData.criPro -= 8;
                Player.Instance.pData.bossAtk -= 5;
                Player.Instance.pData.recovery -= 1;
                break;
        }
    }
}