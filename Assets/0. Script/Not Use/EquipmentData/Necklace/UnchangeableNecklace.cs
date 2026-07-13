using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnchangeableNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Unchangeable Necklace";
        setName = "Unchangeable Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4; // 방어력
                pData.recovery += 1; // 체력 회복
                break;
            case Rarity.Unique:
                pData.def += 6; // 방어력
                pData.recovery += 2; // 체력 회복
                pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Legendary:
                pData.def += 10; // 방어력
                pData.recovery += 3; // 체력 회복
                pData.criPro += 5; // 크리티컬 확률
                pData.bossAtk += 5; // 보스 공격력
                break;
            case Rarity.Mythic:
                pData.def += 15; // 방어력
                pData.recovery += 5; // 체력 회복
                pData.criPro += 10; // 크리티컬 확률
                pData.bossAtk += 10; // 보스 공격력
                data.attackInterval -= data.attackInterval * 0.05f; // 공격속도 +5%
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
                pData.recovery -= 1;
                break;
            case Rarity.Unique:
                pData.def -= 6;
                pData.recovery -= 2;
                pData.criPro -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 10;
                pData.recovery -= 3;
                pData.criPro -= 5;
                pData.bossAtk -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                pData.recovery -= 5;
                pData.criPro -= 10;
                pData.bossAtk -= 10;
                data.attackInterval += data.attackInterval * 0.05f; // 공격속도 원래대로
                break;
        }
    }
}
