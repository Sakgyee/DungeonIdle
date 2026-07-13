using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoneRing : Equipment
{ 
    

    private void Start()
    {
        equipmentName = "Stone Ring";
        setName = "Stone Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 2; // 방어력
                pData.recovery += 1; // 체력 회복
                break;
            case Rarity.Unique:
                pData.def += 4;
                pData.recovery += 2;
                pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Legendary:
                pData.def += 6;
                pData.recovery += 3;
                pData.criPro += 5;
                break;
            case Rarity.Mythic:
                pData.def += 9;
                pData.recovery += 5;
                pData.criPro += 8;
                pData.bossAtk += 3; // 보스 공격력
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
                pData.def -= 2;
                pData.recovery -= 1;
                break;
            case Rarity.Unique:
                pData.def -= 4;
                pData.recovery -= 2;
                pData.criPro -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 6;
                pData.recovery -= 3;
                pData.criPro -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 9;
                pData.recovery -= 5;
                pData.criPro -= 8;
                pData.bossAtk -= 3;
                break;
        }
    }
}
