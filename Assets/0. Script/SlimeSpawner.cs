using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SlimeSpawner : MonoBehaviour
{
    public enum SlimeTier { Gray, Purple, Green, Red }

    [System.Serializable]
    public class SlimePhase
    {
        public SlimeTier tier;
        public GameObject slimePrefab;
        public GameObject spawnEffect;
        public AudioClip spawnSound;
        public float evolveChance;  // 확률 (%)
    }

    public SlimePhase[] slimePhases; // 순서 중요: Gray → Purple → Green → Red
    public Transform spawnPoint;
    public AudioSource audioSource;

    private int hitCount = 0;
    private int currentPhase = 0;
    private GameObject currentSlime;

    private void Start()
    {
        SpawnCurrentSlime();
    }

    public void OnSlimeHit()
    {
        hitCount++;

        if (hitCount >= 5)
        {
            TryEvolve();
            hitCount = 0;
        }
    }

    private void TryEvolve()
    {
        if (currentPhase >= slimePhases.Length - 1)
            return; // 마지막 단계(레드)면 종료

        float roll = Random.Range(0f, 100f);
        float chance = slimePhases[currentPhase].evolveChance;

        if (roll < chance)
        {
            currentPhase++;
            Destroy(currentSlime);
            SpawnCurrentSlime();
        }
        else
        {
            DropEquipment(slimePhases[currentPhase].tier); // 드롭 발생           
            Destroy(currentSlime);
        }
    }

    private void SpawnCurrentSlime()
    {
        var phase = slimePhases[currentPhase];
        currentSlime = Instantiate(phase.slimePrefab, spawnPoint.position, Quaternion.identity);

        if (phase.spawnEffect != null)
            Instantiate(phase.spawnEffect, spawnPoint.position, Quaternion.identity);

        if (phase.spawnSound != null && audioSource != null)
            audioSource.PlayOneShot(phase.spawnSound);

        Debug.Log($"[소환] {phase.tier} 슬라임 등장!");
    }

    // 장비 드랍
    private void DropEquipment(SlimeTier tier)
    {
        int select = Random.Range(0, 2);

        if(select == 0)
        {
            // 무기 인덱스
            int randomWeapon = Random.Range(0, 3);

            switch (randomWeapon)
            {
                case 0:
                    int swIdx = GetWeaponIndexByTier(0, 22,(int)tier);
                    ItemData.Instance.SaveWeaponData(swIdx);

                    Debug.Log($"장비 드랍! 현재 인덱스: {swIdx}");
                    break;
                case 1:
                    int axIdx = GetWeaponIndexByTier(22, 44,(int)tier);
                    ItemData.Instance.SaveWeaponData(axIdx);

                    Debug.Log($"장비 드랍! 현재 인덱스: {axIdx}");
                    break;
                case 2:
                    int haIdx = GetWeaponIndexByTier(44, 66,(int)tier);
                    ItemData.Instance.SaveWeaponData(haIdx);

                    Debug.Log($"장비 드랍! 현재 인덱스: {haIdx}");
                    break;
            }
            
        }
        else
        {
            // 장비 인덱스
            int idx = Random.Range(0, 75);

            Debug.Log($"장비 드랍! 현재 티어와 인덱스: {tier}, {idx}");
            ItemData.Instance.SaveItemData(idx, (int)tier);
        }
     
    }

    // 무기/슬라임 인덱스를 티어별로 (낮은 티어 넓게, 높은 티어 좁게)
    int GetWeaponIndexByTier(int minIdx, int maxIdx, int tier)
    {
        tier = Mathf.Clamp(tier, 0, 3);
        int count = maxIdx - minIdx + 1; // 범위 길이

        // 티어별 비율
        float[] ratio = { 0.45f, 0.27f, 0.18f, 0.10f };

        int[] sizes = new int[4];
        int allocated = 0;

        for (int i = 0; i < 4; i++)
        {
            sizes[i] = Mathf.RoundToInt(count * ratio[i]);
            allocated += sizes[i];
        }

        // 남는 것은 최고 티어에 추가
        int diff = count - allocated;
        sizes[3] += diff;

        int start = minIdx;
        for (int i = 0; i < tier; i++)
            start += sizes[i];

        int end = start + sizes[tier] - 1;

        return Random.Range(start, end + 1);
    }
}