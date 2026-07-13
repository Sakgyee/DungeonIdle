using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Ice Ring";
        setName = "Ice Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 3;
                data.attackInterval -= data.attackInterval * 0.02f; // 공격속도 +2%
                break;
            case Rarity.Unique:
                pData.def += 5;
                data.attackInterval -= data.attackInterval * 0.05f; // 공격속도 +5%
                pData.avoidanceRate += 3; 
                break;
            case Rarity.Legendary:
                pData.def += 8;
                data.attackInterval -= data.attackInterval * 0.08f; // 공격속도 +8%
                pData.avoidanceRate += 5;
                pData.criPro += 4; 
                break;
            case Rarity.Mythic:
                pData.def += 10;
                data.attackInterval -= data.attackInterval * 0.10f; // 공격속도 +10%
                pData.avoidanceRate += 10;
                pData.criPro += 5;
                pData.recovery += 5;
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
                data.attackInterval += data.attackInterval * 0.02f; // 공격속도 원래대로
                break;
            case Rarity.Unique:
                pData.def -= 5;
                data.attackInterval += data.attackInterval * 0.05f;
                pData.avoidanceRate -= 3;
                break;
            case Rarity.Legendary:
                pData.def -= 8;
                data.attackInterval += data.attackInterval * 0.08f;
                pData.avoidanceRate -= 5;
                pData.criPro -= 4;
                break;
            case Rarity.Mythic:
                pData.def -= 10;
                data.attackInterval += data.attackInterval * 0.10f;
                pData.avoidanceRate -= 10;
                pData.criPro -= 5;
                pData.recovery -= 5; // 체력 회복 원래대로
                break;
        }
    }
}
