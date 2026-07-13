using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class ItemData : Singleton<ItemData>
{
    [System.Serializable]
    public class EquipMentData
    {
        public string id;
        public int rarity;
        public int idx;
        public int setID;
        public bool isOwned;

        // 목걸이
        public int avoidanceRate;
        public int upgradePro;
        public int upgradeDis;

        // 반지
        public int goldUp;
        public int expUp;
        public int materialUp;

        //방패
        public int hp;
        public int def;
        public int recovery;
    }
    [System.Serializable]
    public class WeaponData
    {
        public string id;
        public int idx;
        public int upgrade;
        public bool isOwned;

        public int atkDamage;
        public int criPro;
        public int criDamage;
        public int bossAtk;
    }

    [System.Serializable]
    public class EquipmentJson
    {
        public List<EquipMentData> equipMent = new();
    }

    public EquipmentJson equipjsonData;

    [System.Serializable]
    public class WeaponJson
    {
        public List<WeaponData> weapons = new();
    }

    public WeaponJson weaponjsonData;

    // 세트 효과를 정의하는 구조체
    [System.Serializable]
    public struct SetBonus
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
        public int goldBonus;
        public int expBonus;
        public int materialBonus;
    }

    public TextAsset equipJson;
    public TextAsset weaponJson;

    // 세트 효과를 위한 스트링값
    string setInfoString;
    string setinfoValue;
    // 세트 효과 목록
    private Dictionary<int, SetBonus> setBonuses = new Dictionary<int, SetBonus>();


    private string equipPath;
    private string weaponPath;

    private void Awake()
    {
        equipPath = Path.Combine(Application.persistentDataPath, "EquipMent.json");
        weaponPath = Path.Combine(Application.persistentDataPath, "Weapon.json");
    }

    private void Start()
    {
        equipjsonData = JsonUtility.FromJson<EquipmentJson>(equipJson.text);
        weaponjsonData = JsonUtility.FromJson<WeaponJson>(weaponJson.text);

        LoadEquipJson();
        LoadWeaponJson();

        // 장비 초기화
        InitializeSetBonuses();


    }
    public EquipMentData FindItemData(int idx)
    {
        foreach (var item in equipjsonData.equipMent)
        {
            if (idx == item.idx)
            {
                //Debug.Log($"아이템 아이디 : {idx}");

                // 목걸이
                if (idx < 25)
                {
                    EquipGUI.Instance.ItemInfoText(item.id, item.avoidanceRate, item.upgradePro, item.upgradeDis);
                    EquipGUI.Instance.necklaceSetIdx = item.setID;

                    EquipGUI.Instance.avoidanceRateItem = item.avoidanceRate;
                    EquipGUI.Instance.upgradeProItem = item.upgradePro;
                    EquipGUI.Instance.upgradeDisItem = item.upgradeDis;
                }

                // 반지
                else if (idx < 50)
                {
                    EquipGUI.Instance.ItemInfoText(item.id, item.goldUp, item.expUp, item.materialUp);
                    EquipGUI.Instance.ringSetIdx = item.setID;

                    EquipGUI.Instance.goldUpItem = item.goldUp;
                    EquipGUI.Instance.expUpItem = item.expUp;
                    EquipGUI.Instance.materialUpItem = item.materialUp;
                }

                // 방패
                else
                {
                    EquipGUI.Instance.ItemInfoText(item.id, item.hp, item.def, item.recovery);
                    EquipGUI.Instance.shieldSetIdx = item.setID;

                    EquipGUI.Instance.hpItem = item.hp;
                    EquipGUI.Instance.defItem = item.def;
                    EquipGUI.Instance.recoveryItem = item.recovery;

                }
                return item;
            }
        }
        EquipGUI.Instance.PlusPlayerAbility();
        return null;
    }
    public EquipMentData FindItemDataRarity(int idx)
    {
        foreach (var item in equipjsonData.equipMent)
        {
            if (idx == item.idx)
            {
                EquipGUI.Instance.ItemRaritySetting(item.rarity);
                return item;
            }
        }

        return null;
    }
    public List<EquipMentData> FindItemData(List<int> idxs)
    {
        List<EquipMentData> datas = new List<EquipMentData>();
        foreach (var idx in idxs)
        {
            foreach (var item in equipjsonData.equipMent)
            {
                if (idx == item.idx)
                {
                    datas.Add(item);

                    break;
                }
            }
        }

        return datas;
    }

    // 무기 Json
    public WeaponData FindWeaponData(int idx)
    {
        foreach (var item in weaponjsonData.weapons)
        {
            if (idx == item.idx)
            {
                int atk = item.atkDamage;
                int bossAtk = item.bossAtk;
                int criPro = item.criPro;
                int criDam = item.criDamage;
                Player.Instance.WeaponUpdateStats(atk, criPro, criDam, bossAtk);

                WeaponGUI.Instance.WeaponInfoText(item.id, item.atkDamage, item.bossAtk, item.criPro, item.criDamage);
                return item;
            }
        }

        return null;
    }
    // 무기 해제
    public WeaponData FindWeaponDataAndCancel(int idx)
    {
        foreach (var item in weaponjsonData.weapons)
        {
            if (idx == item.idx)
            {
                int atk = -(item.atkDamage);
                int bossAtk = -(item.bossAtk);
                int criPro = -(item.criPro);
                int criDam = -(item.criDamage);
                Player.Instance.WeaponUpdateStats(atk, criPro, criDam, bossAtk);

                return item;
            }
        }

        return null;
    }
    public List<WeaponData> FindWeaponItemData(List<int> idxs)
    {
        List<WeaponData> datas = new List<WeaponData>();
        foreach (var idx in idxs)
        {
            foreach (var item in weaponjsonData.weapons)
            {
                if (idx == item.idx)
                {
                    datas.Add(item);

                    break;
                }
            }
        }
        return datas;
    }
    private void InitializeSetBonuses()
    {
        // 각 세트의 효과를 정의
        setBonuses.Add(0, new SetBonus { setName = "Wood Set", attackBonus = 5, defenseBonus = 5 });
        setBonuses.Add(1, new SetBonus { setName = "Stone Set", defenseBonus = 30, recoveryBonus = 3, accuracyBonus = 10 });
        setBonuses.Add(2, new SetBonus { setName = "Copper Set", attackBonus = 20, avoidanceBonus = 10, criticalChanceBonus = 5 });
        setBonuses.Add(3, new SetBonus { setName = "Iron Set", attackBonus = 25, defenseBonus = 15, criticalDamageBonus = 10, bossAttackBonus = 10 });
        setBonuses.Add(4, new SetBonus { setName = "Silver Set", avoidanceBonus = 15, criticalChanceBonus = 10, defenseBonus = 5 });
        setBonuses.Add(5, new SetBonus { setName = "Gold Set", attackBonus = 30, accuracyBonus = 15, recoveryBonus = 10 });
        setBonuses.Add(6, new SetBonus { setName = "Fire Set", attackBonus = 25, criticalChanceBonus = 15, criticalDamageBonus = 15, bossAttackBonus = 10 });
        setBonuses.Add(7, new SetBonus { setName = "Fast Set", avoidanceBonus = 15, accuracyBonus = 10, criticalChanceBonus = 5 });
        setBonuses.Add(8, new SetBonus { setName = "Lava Set", attackBonus = 45, recoveryBonus = -3, bossAttackBonus = 10, criticalChanceBonus = 5 });
        setBonuses.Add(9, new SetBonus { setName = "Ruby Set", attackBonus = 25, criticalChanceBonus = 10, criticalDamageBonus = 15, avoidanceBonus = 10, bossAttackBonus = 5 });
        setBonuses.Add(10, new SetBonus { setName = "Ice Set", defenseBonus = 25, avoidanceBonus = 15, recoveryBonus = 5, criticalChanceBonus = 5 });
        setBonuses.Add(11, new SetBonus { setName = "Hell Set", attackBonus = 25, defenseBonus = -10, bossAttackBonus = 15, criticalDamageBonus = 10, recoveryBonus = -3 });
        setBonuses.Add(12, new SetBonus { setName = "Blood Set", attackBonus = 25, recoveryBonus = -5, criticalChanceBonus = 15, criticalDamageBonus = 10, bossAttackBonus = 10 });
        setBonuses.Add(13, new SetBonus { setName = "Chill Set", defenseBonus = 25, avoidanceBonus = 15, recoveryBonus = 5, accuracyBonus = 10, criticalChanceBonus = 5 });
        setBonuses.Add(14, new SetBonus { setName = "Nibbling Set", defenseBonus = 25, attackBonus = 15, criticalChanceBonus = 10, bossAttackBonus = 5 });
        setBonuses.Add(15, new SetBonus { setName = "Cursed Set", defenseBonus = 25, recoveryBonus = -5, criticalChanceBonus = 15, criticalDamageBonus = 10, bossAttackBonus = 10 });
        setBonuses.Add(16, new SetBonus { setName = "Incongruity Set", defenseBonus = 25, accuracyBonus = 15, criticalChanceBonus = 10, bossAttackBonus = 5 });
        setBonuses.Add(17, new SetBonus { setName = "Mysterious Set", attackBonus = 25, defenseBonus = 20, avoidanceBonus = 15, recoveryBonus = 5, criticalChanceBonus = 5 });
        setBonuses.Add(18, new SetBonus { setName = "Conviction Set", defenseBonus = 25, attackBonus = 25, criticalChanceBonus = 10, bossAttackBonus = 10, recoveryBonus = 2 });
        setBonuses.Add(19, new SetBonus { setName = "Hideous Set", defenseBonus = 25, attackBonus = 25, criticalDamageBonus = 15, bossAttackBonus = 15, recoveryBonus = 5 });
        setBonuses.Add(20, new SetBonus { setName = "Magic Engineering Set", defenseBonus = 25, accuracyBonus = 15, criticalChanceBonus = 10, bossAttackBonus = 10 });
        setBonuses.Add(21, new SetBonus { setName = "Brilliant Set", defenseBonus = 25, recoveryBonus = 5, criticalChanceBonus = 10, bossAttackBonus = 10 });
        setBonuses.Add(22, new SetBonus { setName = "Truth Set", defenseBonus = 25, attackBonus = 25, criticalChanceBonus = 10, bossAttackBonus = 10, recoveryBonus = 2 });
        setBonuses.Add(23, new SetBonus { setName = "Spooky Set", defenseBonus = 25, avoidanceBonus = 15, criticalDamageBonus = 15, recoveryBonus = 5, bossAttackBonus = 5 });
        setBonuses.Add(24, new SetBonus { setName = "Unchangeable Set", defenseBonus = 25, attackBonus = 25, accuracyBonus = 15, avoidanceBonus = 10, recoveryBonus = 3 });
    }

    public void CheckSetBonus(int setidx)
    {
        Debug.Log("세트 장착");

        int setIndex = setidx;
        ApplySetBonus(setIndex);
    }
    private void ApplySetBonus(int setIndex)
    {
        if (setBonuses.TryGetValue(setIndex, out SetBonus bonus))
        {
            int atk = bonus.attackBonus;
            int def = bonus.defenseBonus;
            float reco = bonus.recoveryBonus;
            int avoidanceRate = bonus.avoidanceBonus;
            int accura = bonus.accuracyBonus;
            int criPro = bonus.criticalChanceBonus;
            int criDam = bonus.criticalDamageBonus;
            int bossAtk = bonus.bossAttackBonus;
            int goldUp = bonus.goldBonus;
            int expUp = bonus.expBonus;
            int materialUp = bonus.materialBonus;
            Player.Instance.EquipSetUpdateStats(atk, def, reco, avoidanceRate, accura, criPro, criDam, bossAtk, goldUp, expUp, materialUp);

            Debug.Log($"세트 보너스 확인 {bonus.setName}");

            // 각 보너스 능력치를 확인하고 0보다 크면 문자열에 추가.
            if (bonus.attackBonus > 0)
            {
                setInfoString += $"공격력 증가\n";
                setinfoValue += $"{bonus.attackBonus}\n";

            }
            if (bonus.defenseBonus > 0)
            {
                setInfoString += $"방어력 증가\n";
                setinfoValue += $"{bonus.defenseBonus}\n";
            }
            if (bonus.recoveryBonus > 0)
            {
                setInfoString += $"체력 회복 증가\n";
                setinfoValue += $"{bonus.recoveryBonus}\n";
            }
            if (bonus.avoidanceBonus > 0)
            {
                setInfoString += $"회피률 증가";
                setinfoValue += $"{bonus.avoidanceBonus}\n";
            }
            if (bonus.accuracyBonus > 0)
            {
                setInfoString += $"명중률 증가\n";
                setinfoValue += $"{bonus.accuracyBonus}\n";
            }
            if (bonus.criticalChanceBonus > 0)
            {
                setInfoString += $"크리티컬 확률 증가\n";
                setinfoValue += $"{bonus.criticalChanceBonus}\n";
            }
            if (bonus.criticalDamageBonus > 0)
            {
                setInfoString += $"크리티컬 데미지 증가\n";
                setinfoValue += $"{bonus.criticalDamageBonus}\n";
            }
            if (bonus.bossAttackBonus > 0)
            {
                setInfoString += $"보스 공격력 증가\n";
                setinfoValue += $"{bonus.bossAttackBonus}\n";
            }
            if (bonus.goldBonus > 0)
            {
                setInfoString += $"골드 획득량 증가\n";
                setinfoValue += $"{bonus.goldBonus}\n";
            }
            if (bonus.expBonus > 0)
            {
                setInfoString += $"경험치 획득량 증가\n";
                setinfoValue += $"{bonus.expBonus}\n";
            }
            if (bonus.materialBonus > 0)
            {
                setInfoString += $"재료 획득량 증가\n";
                setinfoValue += $"{bonus.materialBonus}\n";
            }
            // EquipGUI의 TMP_Text 컴포넌트에 문자열을 할당
            EquipGUI.Instance.setItemInfoText.text = setInfoString;
            EquipGUI.Instance.setItemInfoValue.text = setinfoValue;
        }
    }
    public void SetItemInfoTextReset()
    {
        setInfoString = "";
        setinfoValue = "";
    }
    public void RemoveSetBonus(int setidx)
    {
        int setIndex = setidx;

        // 세트 효과를 제거하는 로직
        if (setBonuses.TryGetValue(setIndex, out SetBonus bonus))
        {
            // 각 속성을 원래 값으로 되돌리기
            int atk = -bonus.attackBonus;
            int def = -bonus.defenseBonus;
            float reco = -bonus.recoveryBonus;
            int avoidanceRate = -bonus.avoidanceBonus;
            int accura = -bonus.accuracyBonus;
            int criPro = -bonus.criticalChanceBonus;
            int criDam = -bonus.criticalDamageBonus;
            int bossAtk = -bonus.bossAttackBonus;
            int goldUp = -bonus.goldBonus;
            int expUp = -bonus.expBonus;
            int materialUp = -bonus.materialBonus;
            Player.Instance.EquipSetUpdateStats(atk, def, reco, avoidanceRate, accura, criPro, criDam, bossAtk, goldUp, expUp, materialUp);
        }
    }
    public EquipMentData SaveItemData(int idx, int rarity)
    {
        if (equipjsonData == null || equipjsonData.equipMent == null || equipjsonData.equipMent.Count == 0)
        {
            Debug.Log("장비 데이터가 없습니다.");
            return null;
        }

        if (idx < 0 || idx >= equipjsonData.equipMent.Count)
        {
            Debug.LogWarning($"idx({idx})가 범위를 벗어났습니다.");
            return null;
        }

        EquipMentData item = equipjsonData.equipMent[idx];

        if (!item.isOwned)
        {
            item.isOwned = true;
            Debug.Log($"새로운 아이템 습득: ID={item.idx}, 이름={item.id}");
        }

        if (rarity > item.rarity)
        {
            int oldRarity = item.rarity;
            item.rarity = rarity;
            Debug.Log($"아이템 갱신됨: ID={item.idx}, 이름={item.id}, 등급 {oldRarity} → {item.rarity}");
        }
        else
        {
            Debug.Log($"아이템 유지됨: ID={item.idx}, 이름={item.id}, 현재 등급 {item.rarity} (새 등급 {rarity})");
        }

        // UI 갱신
        InventoryUI.Instance.ShowItem(item);
        // 장비 UI 갱신
        InventoryUI.Instance.RefreshAll();

        SaveEquipJson();
        return item;
    }
    public WeaponData SaveWeaponData(int idx)
    {
        WeaponData item = weaponjsonData.weapons[idx];

        if (!item.isOwned)
        {
            item.isOwned = true;
            Debug.Log($"새로운 무기 습득: ID={item.idx}, 이름={item.id}, 획득={item.isOwned}");
        }
        else
        {
            Debug.Log($"무기 이미 보유중: ID={item.idx}, 이름={item.id}");
        }

        // UI 갱신
        InventoryUI.Instance.ShowWeapon(item);
        // 장비 UI 갱신
        InventoryUI.Instance.RefreshAll();

        SaveWeaponJson();
        return item;
    }


    public void SaveEquipJson()
    {
        string json = JsonUtility.ToJson(equipjsonData, true);
        File.WriteAllText(equipPath, json);
        Debug.Log("장비 JSON 저장 완료: " + equipPath);
    }

    public void LoadEquipJson()
    {
        if (File.Exists(equipPath))
        {
            string json = File.ReadAllText(equipPath);
            equipjsonData = JsonUtility.FromJson<EquipmentJson>(json);
            Debug.Log("장비 JSON 불러오기 완료");
        }
        else
        {
            equipjsonData = JsonUtility.FromJson<EquipmentJson>(equipJson.text);
            SaveEquipJson();
            Debug.Log("기본 장비 JSON 로드 후 저장 완료");
        }
    }

    public void SaveWeaponJson()
    {
        string json = JsonUtility.ToJson(weaponjsonData, true);
        File.WriteAllText(weaponPath, json);
        Debug.Log("무기 JSON 저장 완료: " + weaponPath);
    }

    public void LoadWeaponJson()
    {
        if (File.Exists(weaponPath))
        {
            string json = File.ReadAllText(weaponPath);
            weaponjsonData = JsonUtility.FromJson<WeaponJson>(json);
            Debug.Log("무기 JSON 불러오기 완료");
        }
        else
        {
            weaponjsonData = JsonUtility.FromJson<WeaponJson>(weaponJson.text);
            SaveWeaponJson();
            Debug.Log("기본 무기 JSON 로드 후 저장 완료");
        }
    }
}
