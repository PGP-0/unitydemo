using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//波次奖励类
[System.Serializable]
public class WaveReward
{
    public enum RewardType
    {
        AttackDamage,
        AttackInterval,
        AttackRange,
        BulletCount,
        Defense,
        MaxHealth,
        Heal
    }

    public RewardType Type;
    public int Level;//1-3
    public int WaveGenerated;//生成奖励的波数

    //获取奖励描述
    public string GetDescription()
    {
        string levelPrefix = $"[Lv.{Level}]";

        switch (Type)
        {
            case RewardType.AttackDamage:
                if (Level == 1) return levelPrefix + "攻击力 +0.5";
                if (Level == 2) return levelPrefix + "攻击力 +1";
                return levelPrefix + "攻击力 +1 + 10%";

            case RewardType.AttackInterval:
                return levelPrefix + $"攻击速度 +{10 * Level}%";

            case RewardType.AttackRange:
                return levelPrefix + $"攻击范围 +{10 * Level}%";

            case RewardType.BulletCount:
                return levelPrefix + $"子弹数量 +{Level - 1}";

            case RewardType.Defense:
                return levelPrefix + $"防御力 +{5 * Level}%";

            case RewardType.MaxHealth:
                return levelPrefix + $"最大生命值 +{10 * Level}%";

            case RewardType.Heal:
                return levelPrefix + $"生命值恢复 +{20 * Level}%";

            default:
                return levelPrefix + "未知奖励";
        }
    }
}

//波次奖励系统
public class WaveRewardSystem : MonoBehaviour
{
    [System.Serializable]
    public class RewardWeight
    {
        public WaveReward.RewardType Type;
        public float BaseWeight = 1f;
        public float[] LevelWeights = new float[3];//每个等级的相对权重 
    }

    public static WaveRewardSystem Instance { get; private set; }

    [Header("波次奖励配置")]
    public List<RewardWeight> rewardWeights = new List<RewardWeight>();
    public int rewardOptionsPerWave = 3;//每个波次完成后提供的奖励数量

    //不同波次的等级概率分布[波次索引][等级]
    private float[][] waveLevelProbabilities = new float[][]
    {
         new float[]{1.0f,1.0f,1.0f},
         new float[]{0.7f,0.3f,0f},
         new float[]{0.5f,0.4f,0.1f},
         new float[]{0.3f,0.5f,0.2f},
    };

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        //初始化默认权重配置
        if (rewardWeights.Count == 0)
        {
            InitializeDefaultWeights();
        }
    }

    //初始化默认权重
    private void InitializeDefaultWeights()
    {
        rewardWeights = new List<RewardWeight>
        {
            new RewardWeight { Type = WaveReward.RewardType.AttackDamage,BaseWeight =1.5f,LevelWeights = new float[]{ 1f,1f,1f} },
            new RewardWeight { Type = WaveReward.RewardType.AttackInterval,BaseWeight =1.2f,LevelWeights = new float[]{ 1f,1f,1f} },
            new RewardWeight { Type = WaveReward.RewardType.AttackRange,BaseWeight =1.0f,LevelWeights = new float[]{ 1f,1f,1f} },
            new RewardWeight { Type = WaveReward.RewardType.BulletCount,BaseWeight =0.5f,LevelWeights = new float[]{ 0f,1f,1.2f} },//等级1权重为0
            new RewardWeight { Type = WaveReward.RewardType.Defense,BaseWeight =1.0f,LevelWeights = new float[]{ 1f,1f,1f} },
            new RewardWeight { Type = WaveReward.RewardType.MaxHealth,BaseWeight =1.1f,LevelWeights = new float[]{ 1f,1f,1f} },
            new RewardWeight { Type = WaveReward.RewardType.Heal,BaseWeight =0.8f,LevelWeights = new float[]{ 1f,1f,1f} }
        };
    }

    //生成波次奖励选项
    public List<WaveReward> GenerateRewardOptions(int currentWave)
    {
        List<WaveReward> rewards = new List<WaveReward>();
        int waveIndex = Mathf.Clamp(currentWave - 1, 0, waveLevelProbabilities.Length - 1);

        for (int i = 0; i < rewardOptionsPerWave; i++)
        {
            rewards.Add(GenerateRandomReward(waveIndex, currentWave));
        }
        return rewards;
    }

    //生成随机奖励
    private WaveReward GenerateRandomReward(int waveIndex, int currentWave)
    {
        WaveReward reward = new WaveReward
        {
            WaveGenerated = currentWave
        };

        //1.随机选择奖励类型（基于权重）
        float totalWeight = 0f;
        foreach(var rw in rewardWeights)
        {
            totalWeight += rw.BaseWeight;
        }

        float randomValue = UnityEngine.Random.Range(0f, totalWeight);
        float weightSum = 0f;

        foreach (var rw in rewardWeights)
        {
            weightSum += rw.BaseWeight;
            if (randomValue <= weightSum)
            {
                reward.Type = rw.Type;
                break;
            }
        }

        //2.随机选择奖励等级(基于波次概率分布)
        float[] levelProbs = waveLevelProbabilities[waveIndex];
        float levelRand = UnityEngine.Random.value;

        if (levelRand < levelProbs[0])
        {
            reward.Level = 1;
        }
        else if (levelRand < levelProbs[1] + levelProbs[1])
        {
            reward.Level = 2;
        }
        else
        {
            reward.Level = 3;
        }

        //子弹等级不能为1
        if (reward.Type == WaveReward.RewardType.BulletCount && reward.Level == 1)
        {
            reward.Level = 2;
        }

        return reward;
    }
}