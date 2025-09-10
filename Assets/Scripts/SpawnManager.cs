using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }//单例

    public Transform EnemySpawnPoint;
    public List<Wave> WaveList;
    public int EnemyCount;

    [Header("奖励系统")]
    public GameObject RewardUIPrefab;

    private int _currentWaveIndex = 0;
    private int _lastEnemyCount = 0;
    public bool AllWavesCompleted { get; private set; } = false;
    private bool _isShowingReward = false;
    private bool _isSpawningWave = false;
    private bool _hasRewardBeenAppliedThisWave = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        FindSpawnPoint();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoad;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;
    }

    //场景加载处理
    private void OnSceneLoad(Scene scene,LoadSceneMode mode)
    {
        FindSpawnPoint();
    }

    //查找怪物生成点
    void FindSpawnPoint()
    {
        if (EnemySpawnPoint == null)
        {
            EnemySpawnPoint = GameObject.FindWithTag("SpawnPoint")?.transform
                           ?? GameObject.Find("EnemySpawnPoint")?.transform;
        }
    }

    //重置生成器
    public void ResetSpawner()
    {
        //停止所有协程
        StopAllCoroutines();

        //重置所有状态
        _currentWaveIndex = 0;
        EnemyCount = 0;
        AllWavesCompleted = false;
        _isShowingReward = false;
        _isSpawningWave = false;
        _hasRewardBeenAppliedThisWave = false;
    }

    //开始波次生成
    public void StartWaveSpawner()
    {
        if (gameObject.activeInHierarchy && !_isSpawningWave)
        {
            _isSpawningWave = true;
            StartCoroutine(SpawnEnemy());
        }
    }

    //生成敌人协程
    public IEnumerator SpawnEnemy()
    {
        AllWavesCompleted = false;
        _lastEnemyCount = 0;

        for (_currentWaveIndex = 0; _currentWaveIndex < WaveList.Count; _currentWaveIndex++)
        {
            Wave wave = WaveList[_currentWaveIndex];
            _hasRewardBeenAppliedThisWave = false;

            //更新波次UI
            GameManager.Instance?.UpdateWaveUI(_currentWaveIndex + 1);

            EnemyCount = 0;
            _lastEnemyCount = 0;

            //Boss波处理
            if (wave.waveType == Wave.WaveType.Boss && wave.bossPrefab != null)
            {
                SpawnEnemy(wave.bossPrefab);
            }
            else
            {
                //普通波处理
                for (int i = 0; i < wave.waveCount; i++)
                {
                    SpawnEnemy(wave.enemyPrefab);
                    if (i < wave.waveCount - 1) yield return new WaitForSeconds(wave.wavetime);
                }
            }

            //等待所有敌人被消灭
            yield return WaitForEnemiesCleared();

            //非最后一波显示奖励
            if (_currentWaveIndex < WaveList.Count - 1)
            {
                yield return new WaitForSeconds(0.5f);
                yield return ShowRewardAndWait(_currentWaveIndex + 1);//波次索引+1=当前波数
            }
        }
        //所有波次完成的时候
        AllWavesCompleted = true;
        _isSpawningWave = false;
        GameManager.Instance?.GameWin();
    }

    //生成敌人
    void SpawnEnemy(GameObject prefab)
    {
        if (EnemySpawnPoint != null && prefab != null)
        {
            Instantiate(prefab, EnemySpawnPoint.position, Quaternion.identity);
            EnemyCount++;
        }
    }

    //等待敌人清除协程
    IEnumerator WaitForEnemiesCleared()
    {
        while (EnemyCount > 0)
        {
            yield return null;
        }
    }

    //显示奖励并等待选择协程
    IEnumerator ShowRewardAndWait(int waveNumber)
    {
        while (EnemyCount > 0)
        {
            yield return null;
        }

        if (!_isShowingReward && !_hasRewardBeenAppliedThisWave)
        {
            ShowRewardSelection(waveNumber);
            while (_isShowingReward) yield return null;
        }
    }

    //显示奖励选择界面
    private void ShowRewardSelection(int waveNumber)
    {
        if (EnemyCount > 0 || !Application.isPlaying || RewardUIPrefab == null)
        {
            return;
        }

        if (_isShowingReward)
        {
            return;
        }

        _isShowingReward = true;
        GameManager.Instance?.PauseGame();

        Canvas rewardCanvas = GameObject.FindObjectOfType<Canvas>();
        if (rewardCanvas == null)
        {
            OnRewardSelected();
            return;
        }

        //实例化UI并重置位置和缩放
        GameObject rewardUI = Instantiate(RewardUIPrefab,rewardCanvas.transform);
        rewardUI.transform.localPosition = Vector3.zero;
        rewardUI.transform.localScale = Vector3.one;

        RewardSelectionUI uiScript = rewardUI.GetComponent<RewardSelectionUI>();
        if (uiScript == null)
        {
            Destroy(rewardUI);
            OnRewardSelected();
            return;
        }

        //生成奖励选项
        List<WaveReward> rewards = WaveRewardSystem.Instance.GenerateRewardOptions(waveNumber);
        uiScript.SetupRewards(rewards);

        //设置回调
        uiScript.OnRewardSelected = OnRewardSelected;
        uiScript.OnRewardAppiled = () =>
        {
            _hasRewardBeenAppliedThisWave = true;
        };

    }

    //查找奖励画布
    Canvas FindRewardCanvas()
    {
        GameObject canvasObj = GameObject.FindGameObjectWithTag("RewardCanvas");
        if (canvasObj != null) return canvasObj.GetComponent<Canvas>();

        canvasObj = GameObject.Find("RewardUICanvas");
        if (canvasObj != null) return canvasObj.GetComponent<Canvas>();

        return FindObjectOfType<Canvas>();
    }


    //奖励选择回调方法
    void OnRewardSelected()
    {
        _isShowingReward = false;
        GameManager.Instance?.ResumeGame();
    }

    //减少敌人数
    public void DecreaseEnemyCount()
    {
        if (EnemyCount > 0)
        {
            EnemyCount--;
            _lastEnemyCount = EnemyCount;
        }
    }
}