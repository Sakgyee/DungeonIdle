using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpookyNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Spooky Necklace";
        setName = "Spooky Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4; // 방어력
                pData.avoidanceRate += 3; // 회피률
                break;
            case Rarity.Unique:
                pData.def += 6; // 방어력
                pData.avoidanceRate += 5; // 회피률
                pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Legendary:
                pData.def += 10; // 방어력
                pData.avoidanceRate += 8; // 회피률
                pData.criPro += 5; // 크리티컬 확률
                pData.bossAtk += 5; // 보스 공격력
                break;
            case Rarity.Mythic:
                pData.def += 15; // 방어력
                pData.avoidanceRate += 10; // 회피률
                pData.criPro += 10; // 크리티컬 확률
                pData.bossAtk += 10; // 보스 공격력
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
                pData.avoidanceRate -= 3;
                break;
            case Rarity.Unique:
                pData.def -= 6;
                pData.avoidanceRate -= 5;
                pData.criPro -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 10;
                pData.avoidanceRate -= 8;
                pData.criPro -= 5;
                pData.bossAtk -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                pData.avoidanceRate -= 10;
                pData.criPro -= 10;
                pData.bossAtk -= 10;
                pData.recovery -= 2;
                break;
        }
    }
}
