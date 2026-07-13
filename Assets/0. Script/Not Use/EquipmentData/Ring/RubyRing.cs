using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RubyRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Ruby Ring";
        setName = "Ruby Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                data.atkDamage += 4; 
                pData.criDamage += 5; 
                break;
            case Rarity.Unique:
                data.atkDamage += 6;
                pData.criDamage += 10;
                pData.recovery += 1;
                break;
            case Rarity.Legendary:
                data.atkDamage += 9;
                pData.criDamage += 15;
                pData.recovery += 2;
                pData.bossAtk += 5; 
                break;
            case Rarity.Mythic:
                data.atkDamage += 12;
                pData.criDamage += 20;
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
                data.atkDamage -= 4;
                pData.criDamage -= 5;
                break;
            case Rarity.Unique:
                data.atkDamage -= 6;
                pData.criDamage -= 10;
                pData.recovery -= 1;
                break;
            case Rarity.Legendary:
                data.atkDamage -= 9;
                pData.criDamage -= 15;
                pData.recovery -= 2;
                pData.bossAtk -= 5;
                break;
            case Rarity.Mythic:
                data.atkDamage -= 12;
                pData.criDamage -= 20;
                pData.recovery -= 5;
                pData.bossAtk -= 10;
                pData.criPro -= 5;
                break;
        }
    }
}
