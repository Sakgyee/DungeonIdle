using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DungeonManager : Singleton<DungeonManager>
{
    public EnemySpawn enemySpawner;         // EnemySpawn 스크립트 참조
    public int currentStage = 1;            // 현재 스테이지
    public int currentLevel = 1;            // 현재 레벨 (1-1, 1-2, ..., 1-10)
    public int maxLevel = 10;               // 최대 레벨
    public TMP_Text stageAndlevel;

    void Awake()
    {
        LoadGameData(); // 데이터 불러오기
    }
    private void Start()
    {
        //currentStage = 1;
        //currentLevel = 1;
        //SaveGameData(); // 데이터 저장
    }
    void Update()
    {
        stageAndlevel.text = $"{currentStage} - {currentLevel}";
        // EnemySpawn에 현재 레벨 정보 전달
        if (enemySpawner != null)
        {
            enemySpawner.currentLevel = currentLevel;
        }
    }

    // 다음 스테이지로 이동
    public void GoToNextStage()
    {
        if (currentLevel < maxLevel)
        {
            currentLevel++;
        }
        else
        {
            currentStage++;
            currentLevel = 1; // 레벨 초기화
        }
        SaveGameData(); // 데이터 저장
    }
    // 이전 스테이지로 이동
    public void GoToBackStage()
    {
        if (currentLevel < 1)
        {
            // 바로 스테이지 새시작
            EnemyPooling.Instance.Clear();
            EnemySpawn.Instance.Start();
        }
        else
        {
            // 레벨 1 감소하고 스테이지 재시작
            currentLevel--;
            EnemyPooling.Instance.Clear();
            EnemySpawn.Instance.Start();
        }
        SaveGameData(); // 데이터 저장
    }
    // 게임 데이터 저장
    public void SaveGameData()
    {
        PlayerPrefs.SetInt("CurrentStage",currentStage); // 스테이지 저장
        PlayerPrefs.SetInt("CurrentLevel",currentLevel); // 레벨 저장
        PlayerPrefs.Save(); // PlayerPrefs 저장
    }

    // 게임 데이터 불러오기
    public void LoadGameData()
    {
        currentStage = PlayerPrefs.GetInt("CurrentStage", 1); // 스테이지 불러오기 (기본값 1)
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1); // 레벨 불러오기 (기본값 1)
    }
}