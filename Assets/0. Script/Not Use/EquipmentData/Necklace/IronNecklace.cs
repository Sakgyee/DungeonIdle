using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Iron Necklace";
        setName = "Iron Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4;
                pData.recovery += 1;
                break;
            case Rarity.Unique:
                pData.def += 6;
                pData.recovery += 2;
                data.atkDamage += 3;
                break;
            case Rarity.Legendary:
                pData.def += 8;
                pData.recovery += 3;
                data.atkDamage += 6;
                pData.criPro += 3;
                break;
            case Rarity.Mythic:
                pData.def += 12;
                pData.recovery += 5;
                data.atkDamage += 10;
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
                pData.recovery -= 1;
                break;
            case Rarity.Unique:
                pData.def -= 6;
                pData.recovery -= 2;
                data.atkDamage -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 8;
                pData.recovery -= 3;
                data.atkDamage -= 6;
                pData.criPro -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 12;
                pData.recovery -= 5;
                data.atkDamage -= 10;
                pData.criPro -= 5;
                pData.bossAtk -= 5;
                break;
        }
    }
}
