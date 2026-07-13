using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Lava Necklace";
        setName = "Lava Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.atkDamage += 5;
                pData.bossAtk += 2;
                break;
            case Rarity.Unique:
                data.atkDamage += 8;
                pData.recovery += 1;
                pData.bossAtk += 3; 
                break;
            case Rarity.Legendary:
                data.atkDamage += 12;
                pData.recovery += 2;
                pData.bossAtk += 5;
                break;
            case Rarity.Mythic:
                data.atkDamage += 15;
                pData.recovery += 5;
                pData.bossAtk += 10;
                pData.criPro += 5;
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
                data.atkDamage -= 5;
                pData.bossAtk -= 2;
                break;
            case Rarity.Unique:
                data.atkDamage -= 8;
                pData.recovery -= 1;
                pData.bossAtk -= 3;
                break;
            case Rarity.Legendary:
                data.atkDamage -= 12;
                pData.recovery -= 2;
                pData.bossAtk -= 5;
                break;
            case Rarity.Mythic:
                data.atkDamage -= 15;
                pData.recovery -= 5;
                pData.bossAtk -= 10;
                pData.criPro -= 5;
                break;
        }
    }
}
