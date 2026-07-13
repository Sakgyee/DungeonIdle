using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Data", menuName = "SetItem Data")]
public class SetItemData : ScriptableObject
{
    public string setName;
    public int defenseBonus;
    public int recoveryBonus;
    public int attackBonus;
    public int accuracyBonus;
    public int criticalChanceBonus;
    public int criticalDamageBonus;
    public int bossAttackBonus;
    public int avoidanceBonus;
    public int attackIntervalBonus;
    public int goldBonus;
    public int expBonus;
    public int materialBonus;
}
