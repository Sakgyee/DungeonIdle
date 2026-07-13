using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldNecklace : Equipment
{
    public int def = 4;
    private void Start()
    {
        equipmentName = "Gold Necklace";
        setName = "Gold Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정

        def = (rarity != Rarity.Mythic) ? ((int)Rarity.Rare + 1) * 2:12;
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4;
                pData.goldUp += 5;
                break;
            case Rarity.Unique:
                pData.def += 6;
                pData.goldUp += 100;
                pData.expUp += 50;
                break;
            case Rarity.Legendary:
                pData.def += 8;
                pData.goldUp += 150;
                pData.expUp += 100;
                pData.criPro += 3;
                break;
            case Rarity.Mythic:
                pData.def += 12;
                pData.goldUp += 200;
                pData.expUp += 150;
                pData.criPro += 5;
                pData.bossAtk += 5;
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
                pData.goldUp -= 5;
                break;
            case Rarity.Unique:
                pData.def -= 6;
                pData.goldUp -= 10;
                pData.expUp -= 5;
                break;
            case Rarity.Legendary:
                pData.def -= 8;
                pData.goldUp -= 15;
                pData.expUp -= 10;
                pData.criPro -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 12;
                pData.goldUp -= 20;
                pData.expUp -= 15;
                pData.criPro -= 5;
                pData.bossAtk -= 5;
                break;
        }
    }
}
