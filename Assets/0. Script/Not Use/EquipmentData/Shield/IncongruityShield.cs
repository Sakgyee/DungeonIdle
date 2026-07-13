using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncongruityShield : Equipment
{
    

    private void Start()
    {
        equipmentName = "Incongruity Shield";
        setName = "Incongruity Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 5; // 방어력
                data.attackInterval += data.attackInterval * 0.02f; // 공격속도 -2%
                break;
            case Rarity.Unique:
                pData.def += 8; // 방어력
                data.attackInterval += data.attackInterval * 0.04f; // 공격속도 -4%
                pData.accuracy += 3; // 명중률
                break;
            case Rarity.Legendary:
                pData.def += 12; // 방어력
                data.attackInterval += data.attackInterval * 0.06f; // 공격속도 -6%
                pData.accuracy += 5; // 명중률
                pData.criPro += 2; // 크리티컬 확률
                break;
            case Rarity.Mythic:
                pData.def += 15; // 방어력
                data.attackInterval += data.attackInterval * 0.08f; // 공격속도 -8%
                pData.accuracy += 10; // 명중률
                pData.criPro += 5; // 크리티컬 확률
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
                data.attackInterval -= data.attackInterval * 0.02f; // 공격속도 원래대로
                break;
            case Rarity.Unique:
                pData.def -= 8;
                data.attackInterval -= data.attackInterval * 0.04f; // 공격속도 원래대로
                pData.accuracy -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 12;
                data.attackInterval -= data.attackInterval * 0.06f; // 공격속도 원래대로
                pData.accuracy -= 5;
                pData.criPro -= 2;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                data.attackInterval -= data.attackInterval * 0.08f; // 공격속도 원래대로
                pData.accuracy -= 10;
                pData.criPro -= 5;
                pData.bossAtk -= 10;
                break;
        }
    }
}
