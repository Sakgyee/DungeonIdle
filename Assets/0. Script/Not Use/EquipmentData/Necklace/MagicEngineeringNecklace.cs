using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicEngineeringNecklace : Equipment
{

    private void Start()
    {
        equipmentName = "Magic Engineering Necklace";
        setName = "Magic Engineering Set";
        rarity = Rarity.Rare; // 기본 등급을 레어로 설정
    }

    public override void Equip()
    {
        Debug.Log($"{equipmentName} equipped. Rarity: {rarity}");

        switch (rarity)
        {
            case Rarity.Rare:
                pData.def += 4; // 방어력
                data.attackInterval -= data.attackInterval * 0.03f; // 공격속도 +3%
                break;
            case Rarity.Unique:
                pData.def += 6; // 방어력
                data.attackInterval -= data.attackInterval * 0.05f; // 공격속도 +5%
                pData.avoidanceRate += 2; // 회피률
                break;
            case Rarity.Legendary:
                pData.def += 10; // 방어력
                data.attackInterval -= data.attackInterval * 0.08f; // 공격속도 +8%
                pData.avoidanceRate += 4; // 회피률
                pData.criPro += 3; // 크리티컬 확률
                break;
            case Rarity.Mythic:
                pData.def += 15; // 방어력
                data.attackInterval -= data.attackInterval * 0.12f; // 공격속도 +12%
                pData.avoidanceRate += 6; // 회피률
                pData.criPro += 5; // 크리티컬 확률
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
                pData.def -= 4;
                data.attackInterval += data.attackInterval * 0.03f; // 공격속도 원래대로
                break;
            case Rarity.Unique:
                pData.def -= 6;
                data.attackInterval += data.attackInterval * 0.05f; // 공격속도 원래대로
                pData.avoidanceRate -= 2;
                break;
            case Rarity.Legendary:
                pData.def -= 10;
                data.attackInterval += data.attackInterval * 0.08f; // 공격속도 원래대로
                pData.avoidanceRate -= 4;
                pData.criPro -= 3;
                break;
            case Rarity.Mythic:
                pData.def -= 15;
                data.attackInterval += data.attackInterval * 0.12f; // 공격속도 원래대로
                pData.avoidanceRate -= 6;
                pData.criPro -= 5;
                pData.bossAtk -= 5;
                break;
        }
    }
}
