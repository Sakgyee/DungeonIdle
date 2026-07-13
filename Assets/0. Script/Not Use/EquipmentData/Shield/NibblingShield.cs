using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NibblingShield : Equipment
{ 
    

    private void Start()
    {
        equipmentName = "Nibbling Shield";
        setName = "Nibbling Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 5; // 방어력
                pData.avoidanceRate += 2; // 회피률
                break;
            case Rarity.Unique:
                pData.def += 8; // 방어력
                pData.avoidanceRate += 4; // 회피률
                pData.accuracy += 3; // 명중률
                break;
            case Rarity.Legendary:
                pData.def += 12; // 방어력
                pData.avoidanceRate += 6; // 회피률
                pData.accuracy += 5; // 명중률
                pData.criPro += 2; // 크리티컬 확률
                break;
            case Rarity.Mythic:
                pData.def += 15; // 방어력
                pData.avoidanceRate += 10; // 회피률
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
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Unique:
                pData.def -= 8;
                pData.avoidanceRate -= 4;
                pData.accuracy -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 12;
                pData.avoidanceRate -= 6;
                pData.accuracy -= 5;
                pData.criPro -= 2;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                pData.avoidanceRate -= 10;
                pData.accuracy -= 10;
                pData.criPro -= 5;
                pData.bossAtk -= 10;
                break;
        }
    }
}
