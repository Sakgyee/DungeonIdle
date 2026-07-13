using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Ice Necklace";
        setName = "Ice Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4; 
                pData.recovery += 2; 
                break;
            case Rarity.Unique:
                pData.def += 6;
                pData.recovery += 4; 
                pData.avoidanceRate += 2; 
                break;
            case Rarity.Legendary:
                pData.def += 10;
                pData.recovery += 6; 
                pData.avoidanceRate += 5;
                break;
            case Rarity.Mythic:
                pData.def += 15;
                pData.recovery += 10; 
                pData.avoidanceRate += 10;
                pData.criPro += 3;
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
                pData.recovery -= 2;
                break;
            case Rarity.Unique:
                pData.def -= 6;
                pData.recovery -= 4;
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Legendary:
                pData.def -= 10;
                pData.recovery -= 6;
                pData.avoidanceRate -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                pData.recovery -= 10;
                pData.avoidanceRate -= 10;
                pData.criPro -= 3;
                break;
        }
    }
}
