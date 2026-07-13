using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Rarity { Rare, Unique, Legendary, Mythic } // 등급 정의

public abstract class Equipment : MonoBehaviour
{
    public string equipmentName; // 장비의 이름
    public string setName; // 장비 세트 이름
    public Rarity rarity; // 장비의 레어리티

    protected EnemyData data = new EnemyData();
    protected PlayerData pData = new PlayerData();

    public void SetRarity(Rarity newRarity)
    {
        rarity = newRarity;
    }

    // 장비의 기본 기능을 정의하는 추상 메서드
    public abstract void Equip();
    public abstract void Unequip();
}