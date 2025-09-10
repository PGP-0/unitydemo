using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI引用")]
    public GameObject StartPanel;
    public GameObject WinPanel;
    public GameObject LosePanel;
    public TMP_Text WaveText;

    public MainCastleBehavior MainCastle;
    public SpawnManager SpawnManager;

    private bool _isGameActive = false;
    private bool _isInitialized = false;

    private Button startButton;
    private Button winButton;
    private Button loseButton;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        } 
    }

    private void Start()
    {
        InitializeReferences();
    }

    //场景加载处理
    void OnSceneLoaded(Scene scene,LoadSceneMode mode)
    {
        Debug.Log("场景加载:" + scene.name);
        InitializeReferences();
    }

    //初始化引用
    void InitializeReferences()
    {
        //查找UI面板
        FindUIReferences();

        MainCastle = FindObjectOfType<MainCastleBehavior>();
        SpawnManager = FindObjectOfType<SpawnManager>();

        //重新绑定事件
        if (MainCastle != null)
        {
            MainCastle.OnBaseDestroyed -= HandleBaseDestroyed;//先取消旧的绑定
            MainCastle.OnBaseDestroyed += HandleBaseDestroyed;
        }

        //重新绑定按钮事件
        BindButtonEvent();

        _isInitialized = true;
        ResetGameState();
    }

    //查找UI引用方法
    void FindUIReferences()
    {
        //使用标签或特定名称查找
        var canvas = GameObject.FindWithTag("MainCanvas")?? GameObject.Find("MainCanvas");

        if (canvas != null)
        {
            Debug.Log("找到了画布:" + canvas.name);

            StartPanel = FindChildByName(canvas.transform,"StartPanel");
            WinPanel = FindChildByName(canvas.transform,"WinPanel");
            LosePanel = FindChildByName(canvas.transform,"LosePanel");

            var waveTextObj = FindChildByName(canvas.transform, "WaveText");
            if (waveTextObj != null)
            {
                WaveText = waveTextObj.GetComponent<TMP_Text>();
                Debug.Log("WaveText已找到且分配:" + (WaveText != null));
            }
            else
            {
                Debug.LogWarning("WaveText没有在MainCanvas中找到");
            }
        }
        else
        {
            Debug.LogWarning("MainCanvas没有被找到");
        }

        //GameObject waveTextObj = GameObject.FindWithTag("WaveTextTag");
        
    }

    //按名称查找子对象
    GameObject FindChildByName(Transform parent,string name)
    {
        if (parent == null) return null;

        foreach (Transform child in parent)
        {
            if (child.name == name) return child.gameObject;

            var found = FindChildByName(child,name);
            if (found != null) return found;
        }
        return null;
    }

    //绑定按钮事件方法
    void BindButtonEvent()
    {
        BindButton(StartPanel, "StartButton", StartGame);
        BindButton(WinPanel, "WinButton", RestartGame);
        BindButton(LosePanel, "LoseButton", RestartGame);
    }

    void BindButton(GameObject panel,string buttonName,UnityEngine.Events.UnityAction action)
    {
        if (panel != null)
        {
            Button button = FindButtonInChildren(panel.transform,buttonName);
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(action);
            }
        }
    }

    //查找子对象中的按钮
    Button FindButtonInChildren(Transform parent,string name)
    {
        if (parent == null) return null;

        foreach (Transform child in parent)
        {
            if (child.name == name)
            {
                var button = child.GetComponent<Button>();
                if (button != null) return button;
            }

            //递归查找
            var found = FindButtonInChildren(child, name);
            if (found != null) return found;
        }
        return null;
    }

    //重置游戏状态
    void ResetGameState()
    {
        _isGameActive = false;
        PauseGame();

        //确保面板存在后再操作
        SetPanelActive(StartPanel, true);
        SetPanelActive(WinPanel, false);    
        SetPanelActive(LosePanel, false);

        if (WaveText != null)
        {
            WaveText.text = "Wave:0/0";
            WaveText.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("重置游戏状态后WaveText为空");
        }

        //重置游戏对象
        if (MainCastle != null) MainCastle.ResetCastle();
        if (SpawnManager != null) SpawnManager.ResetSpawner();
    }

    //开始游戏
    public void StartGame()
    {
        if (!_isInitialized) InitializeReferences();
        if (SpawnManager == null) return;

        ResumeGame();
        _isGameActive = true;

        if (StartPanel != null) StartPanel.SetActive(false);
        if (WaveText != null) 
        {
            WaveText.gameObject.SetActive(true);
            UpdateWaveUI(1);
        }
        else
        {
            Debug.LogWarning("WaveText在开始游戏中为空");
        }
        
        SpawnManager.StartWaveSpawner();
    }

    //更新UI波次
    public void UpdateWaveUI(int currentWave)
    {
        if (WaveText != null && SpawnManager != null)
        {
            WaveText.text = $"Wave:{currentWave}/{SpawnManager.WaveList.Count}";
        }
    }

    //主堡被摧毁处理
    void HandleBaseDestroyed()
    {
        if (!_isGameActive) return;
        GameOver(false);
    }

    //游戏胜利
    public void GameWin()
    {
        if (!_isGameActive) return;
        GameOver(true);
    }

    //游戏结束处理
    void GameOver(bool isWin)
    {
        PauseGame();
        _isGameActive = false;
        if (isWin) 
            SetPanelActive(WinPanel,true);
        else 
            SetPanelActive(LosePanel, true);
        if (WaveText != null) 
            WaveText.gameObject.SetActive(false);
    }    

    //重新开始游戏
    public void RestartGame()
    {
        //清理事件订阅
        if (MainCastle != null)
        {
            MainCastle.OnBaseDestroyed -= HandleBaseDestroyed;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    //暂停游戏
    public void PauseGame()
    {
        if (Time.timeScale > 0)
        {
            Time.timeScale = 0;
        }
    }

    //恢复游戏
    public void ResumeGame()
    {
        if (Time.timeScale == 0)
        {
            Time.timeScale = 1;
        }
    }

    //设置面板激活状态
    private void SetPanelActive(GameObject panel,bool active)
    {
        if (panel != null) panel.SetActive(active);
    }

    private void OnDestroy()
    {
        if (MainCastle != null)
        {
            MainCastle.OnBaseDestroyed -= HandleBaseDestroyed;
        }

        //取消场景加载时间
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
