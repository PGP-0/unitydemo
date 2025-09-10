using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;

public class RewardSelectionUI : MonoBehaviour
{
    [Header("UI元素")]
    public Transform buttonContainer;
    public GameObject rewardButtonPrefab;

    private List<WaveReward> currentRewards;
    private Canvas _canvas;
    private bool isRewardSelected = false;

    //回调事件
    public System.Action OnRewardSelected;
    public System.Action OnRewardAppiled;

    private void Awake()
    {
        _canvas = GetComponentInParent<Canvas>();
    }

    private void Start()
    {
        //设置网络布局
        GridLayoutGroup grid = buttonContainer.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            grid.cellSize = new Vector2(190, 120);
            grid.spacing = new Vector2(20, 20);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
        }
    }

    //设置奖励选项
    public void SetupRewards(List<WaveReward> rewards)
    {
        //显示UI
        gameObject.SetActive(true);

        //确保UI在最高层
        if (_canvas != null)
        {                                                                                                                                                                                                                              
            _canvas.overrideSorting = true;
            _canvas.sortingOrder = 100;
        }
        
        currentRewards = rewards;
        transform.SetAsLastSibling();//在顶层显示

        //设置CanvasGroup属性
        CanvasGroup group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = true;
        group.interactable = true;

        //清空容器
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        //创建奖励按钮
        foreach (var reward in rewards)
        {
            GameObject buttonObj = Instantiate(rewardButtonPrefab,buttonContainer);
            RewardButton rewardButton = buttonObj.GetComponent<RewardButton>();

            if (rewardButton != null)
            {
                rewardButton.Initialize(reward,this);
            }
        }

        //强制刷新布局
        LayoutRebuilder.ForceRebuildLayoutImmediate(buttonContainer.GetComponent<RectTransform>());
        Canvas.ForceUpdateCanvases();

        gameObject.SetActive(true);
        StartCoroutine(PauseGameCoroutine());//暂停游戏
    }

    //选择奖励
    public void SelectReward(WaveReward reward)
    {
        //防止重复处理
        if (isRewardSelected) return;
        isRewardSelected = true;
        
        //应用奖励到主堡
        MainCastleBehavior castle = FindObjectOfType<MainCastleBehavior>();
        if (castle != null)
        {
            castle.ApplyReward(reward);
        }

        //通知奖励已应用
        OnRewardAppiled?.Invoke();
        OnRewardSelected?.Invoke();

        Time.timeScale = 1;//恢复游戏
        StartCoroutine(CloseUIAfterFrame());
    }

    //暂停游戏协程
    private IEnumerator PauseGameCoroutine()
    {
        Time.timeScale = 0f;
        yield return null;
    } 
    
    //关闭UI协程
    private IEnumerator CloseUIAfterFrame()
    {
        yield return null;

        if (_canvas != null)
        {
            _canvas.overrideSorting = false;
        }

        Destroy(gameObject);
    }
}