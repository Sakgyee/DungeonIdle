using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncongruityNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Incongruity Necklace";
        setName = "Incongruity Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4; // 방어력
                data.attackInterval += data.attackInterval * 0.05f; // 공격속도 -5%
                break;
            case Rarity.Unique:
                pData.def += 6; // 방어력
                data.attackInterval += data.attackInterval * 0.10f; // 공격속도 -10%
                pData.accuracy += 2; // 명중률
                break;
            case Rarity.Legendary:
                pData.def += 10; // 방어력
                data.attackInterval += data.attackInterval * 0.15f; // 공격속도 -15%
                pData.accuracy += 5; // 명중률
                pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Mythic:
                pData.def += 15; // 방어력
                data.attackInterval += data.attackInterval * 0.20f; // 공격속도 -20%
                pData.accuracy += 10; // 명중률
                pData.criPro += 5; // 크리티컬 확률
                pData.recovery += 2; // 체력 회복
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
                data.attackInterval -= data.attackInterval * 0.05f; // 공격속도 원래대로
                break;
            case Rarity.Unique:
                pData.def -= 6;
                data.attackInterval -= data.attackInterval * 0.10f; // 공격속도 원래대로
                pData.accuracy -= 2;
                break;
            case Rarity.Legendary:
                pData.def -= 10;
                data.attackInterval -= data.attackInterval * 0.15f; // 공격속도 원래대로
                pData.accuracy -= 5;
                pData.criPro -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                data.attackInterval -= data.attackInterval * 0.20f; // 공격속도 원래대로
                pData.accuracy -= 10;
                pData.criPro -= 5;
                pData.recovery -= 2;
                break;
        }
    }
}
