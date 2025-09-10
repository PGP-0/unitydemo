using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class RewardButton : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    [Header("UI元素")]
    public TMP_Text descriptionText;

    [Header("悬停效果")]
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(0.9f,0.9f,0.9f);
    public float hoverScale = 1.05f;

    private WaveReward reward;
    private RewardSelectionUI uiController;
    private Button button;
    private Image buttonImage;
    private Vector3 originalScale;
    private bool isProcessingClick = false;

    [System.Serializable]
    public class RewardEvent : UnityEvent<WaveReward> { }
    public RewardEvent onClickEvent = new RewardEvent();

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button == null)
        {
            Debug.LogError("RewardButton缺少Button组件");
        }
        else
        {
            button.onClick.AddListener(OnClick);
        }

        buttonImage = GetComponent<Image>();
        if (buttonImage != null)
        {
            buttonImage.color = normalColor;
        }

        //确保Image启用了射线检测
        if (buttonImage != null)
        {
            buttonImage.raycastTarget = true;
        }

        //确保有图像用于射线检测
        if (GetComponent<Image>() == null)
        {
            gameObject.AddComponent<Image>().color = new Color(0,0,0,0.01f);
        }

        originalScale = transform.localScale;//存储原始缩放值
    }
    
    //初始化按钮
    public void Initialize(WaveReward rewardData, RewardSelectionUI controller)
    {
        reward = rewardData; 
        uiController = controller;
        descriptionText.text = reward.GetDescription();//设置文本内容

        //设置文本区域
        descriptionText.rectTransform.anchorMin = new Vector2(0.1f, 0.1f);
        descriptionText.rectTransform.anchorMax = new Vector2(0.9f, 0.9f);
        descriptionText.rectTransform.offsetMin = Vector2.zero;
        descriptionText.rectTransform.offsetMax = Vector2.zero;

        descriptionText.enableWordWrapping = true;
        descriptionText.overflowMode = TextOverflowModes.Truncate;

        //根据文本长度动态调整字体大小
        int textLength = descriptionText.text.Length;
        descriptionText.enableAutoSizing = true;

        if (textLength > 40)
        {
            descriptionText.fontSizeMin = 14;
            descriptionText.fontSizeMax = 18;
        }
        else if (textLength > 30)
        {
            descriptionText.fontSizeMin = 16;
            descriptionText.fontSizeMax = 20;
        }
        else
        {
            descriptionText.fontSizeMin = 18;
            descriptionText.fontSizeMax = 24;
        }

        //设置边距
        descriptionText.margin = new Vector4(15, 10, 15, 10);
        //强制刷新文本
        descriptionText.ForceMeshUpdate();
    }

    //指针进入处理
    public void OnPointerEnter(PointerEventData eventData)                                         
    {
        if (buttonImage != null)
        {
            buttonImage.color = hoverColor;
        }
        transform.localScale = originalScale * hoverScale;
    }

    //指针退出处理
    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonImage != null)
        {
            buttonImage.color = normalColor;
        }
        transform.localScale = originalScale;
    }

    //点击处理
    public void OnClick()
    {
        //防止重入
        if (isProcessingClick) return;
        isProcessingClick = true;

        try
        {
            if (uiController != null)
            {
                uiController.SelectReward(reward);
            }
        }
        finally
        {
            isProcessingClick = false;
        }

        if (buttonImage != null)
        {
            buttonImage.color = normalColor;
        }
        transform.localScale = originalScale;
    }
}