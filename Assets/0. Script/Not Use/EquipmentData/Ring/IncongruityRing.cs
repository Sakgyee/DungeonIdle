using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncongruityRing : Equipment
{
    

    private void Start()
    {
        equipmentName = "Incongruity Ring";
        setName = "Incongruity Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 3; // 방어력
                data.attackInterval += data.attackInterval * 0.03f; // 공격속도 -3%
                break;
            case Rarity.Unique:
                pData.def += 5; // 방어력
                data.attackInterval += data.attackInterval * 0.06f; // 공격속도 -6%
                pData.avoidanceRate += 2; // 회피률
                break;
            case Rarity.Legendary:
                pData.def += 8; // 방어력
                data.attackInterval += data.attackInterval * 0.10f; // 공격속도 -10%
                pData.avoidanceRate += 4; // 회피률
                pData.criDamage += 5; // 크리티컬 데미지
                break;
            case Rarity.Mythic:
                pData.def += 10; // 방어력
                data.attackInterval += data.attackInterval * 0.15f; // 공격속도 -15%
                pData.avoidanceRate += 6; // 회피률
                pData.criDamage += 10; // 크리티컬 데미지
                pData.bossAtk += 5; // 보스 공격력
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
                data.attackInterval -= data.attackInterval * 0.03f; // 공격속도 원래대로
                break;
            case Rarity.Unique:
                pData.def -= 5;
                data.attackInterval -= data.attackInterval * 0.06f; // 공격속도 원래대로
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Legendary:
                pData.def -= 8;
                data.attackInterval -= data.attackInterval * 0.10f; // 공격속도 원래대로
                pData.avoidanceRate -= 4;
                pData.criDamage -= 5;
                break;
            case Rarity.Mythic:
                pData.def -= 10;
                data.attackInterval -= data.attackInterval * 0.15f; // 공격속도 원래대로
                pData.avoidanceRate -= 6;
                pData.criDamage -= 10;
                pData.bossAtk -= 5;
                break;
        }
    }
}
