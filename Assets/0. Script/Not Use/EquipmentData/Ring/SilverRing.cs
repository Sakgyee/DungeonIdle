using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SilverRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Silver Ring";
        setName = "Silver Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 2;
                data.attackInterval -= data.attackInterval * 0.03f; // 공격속도 +3%
                break;
            case Rarity.Unique:
                pData.def += 4;
                data.attackInterval -= data.attackInterval * 0.06f; // 공격속도 +6%
                pData.accuracy += 2;
                break;
            case Rarity.Legendary:
                pData.def += 6;
                data.attackInterval -= data.attackInterval * 0.10f; // 공격속도 +10%
                pData.accuracy += 5;
                pData.criDamage += 5; // 크리티컬 데미지
                break;
            case Rarity.Mythic:
                pData.def += 8;
                data.attackInterval -= data.attackInterval * 0.15f; // 공격속도 +15%
                pData.accuracy += 10;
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
                pData.def -= 2;
                data.attackInterval += data.attackInterval * 0.03f; // 공격속도 원래대로
                break;
            case Rarity.Unique:
                pData.def -= 4;
                data.attackInterval += data.attackInterval * 0.06f;
                pData.accuracy -= 2;
                break;
            case Rarity.Legendary:
                pData.def -= 6;
                data.attackInterval += data.attackInterval * 0.10f;
                pData.accuracy -= 5;
                pData.criDamage -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 8;
                data.attackInterval += data.attackInterval * 0.15f;
                pData.accuracy -= 10;
                pData.criDamage -= 10;
                pData.bossAtk -= 7;
                break;
        }
    }
}
