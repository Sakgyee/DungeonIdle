using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Gold Ring";
        setName = "Gold Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 3;
                pData.goldUp += 3;
                break;
            case Rarity.Unique:
                pData.def += 5;
                pData.goldUp += 5;
                pData.expUp += 3;
                break;
            case Rarity.Legendary:
                pData.def += 7;
                pData.goldUp += 8;
                pData.expUp += 5;
                pData.criDamage += 5;
                break;
            case Rarity.Mythic:
                pData.def += 10;
                pData.goldUp += 12;
                pData.expUp += 10;
                pData.criDamage += 10;
                pData.bossAtk += 7;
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
                pData.goldUp -= 3;
                break;
            case Rarity.Unique:
                pData.def -= 5;
                pData.goldUp -= 5;
                pData.expUp -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 7;
                pData.goldUp -= 8;
                pData.expUp -= 5;
                pData.criDamage -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 10;
                pData.goldUp -= 12;
                pData.expUp -= 10;
                pData.criDamage -= 10;
                pData.bossAtk -= 7;
                break;
        }
    }
}
