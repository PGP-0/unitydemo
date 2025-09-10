using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MainCastleBehavior : MonoBehaviour
{
    [Header("基本属性")]
    public float MaxHealth = 100f;
    public float AttackDamage = 2f;
    public float AttackInterval = 1f;
    public float AttackRange = 10f;
    public float Defense = 0f;
    public GameObject BulletPrefab;
    public event Action OnBaseDestroyed;//城堡被摧毁触发的事件

    [Header("对象池")]
    public BulletPool BulletPool;

    [Header("子弹发射设置")]
    public float BulletSpawnInterval = 0.2f;//子弹之间发射的间隔

    [Header("血条UI")]
    public HealthBar HealthBar;

    public float _currentHealth;
    private bool _isAttacking = false;
    private float _attackTimer;
    private int _bulletCount = 1;
    private Transform _attackPoint;
    private LayerMask _enemyLayer;

    void Start()
    {
        _currentHealth = MaxHealth;

        //初始化血条UI
        if (HealthBar != null)
        {
            HealthBar.SetMaxHealth(_currentHealth);
        }

        //设置主堡攻击点
        _attackPoint = transform.Find("AttackPoint");
        if (_attackPoint == null)
        {
            _attackPoint = new GameObject("AttackPoint").transform;
            _attackPoint.SetParent(transform);
            _attackPoint.localPosition = new Vector2(0.5f,0.5f);
        }

        _enemyLayer = LayerMask.GetMask("Enemy");//预缓存层级
    }

    void Update()
    {
        _attackTimer += Time.deltaTime;//累积每帧时间
        if (_attackTimer >= AttackInterval)
        {
            AttackNearestEnemy();
            _attackTimer = 0;
        }
    }

    //主堡受到伤害
    public void TakeDamage(float damage)
    {
        float actualDamage = damage * (1 - Defense);
        _currentHealth -= actualDamage;

        //更新血条UI
        if (HealthBar != null)
        {
            HealthBar.SetHealth(_currentHealth);
        }

        Debug.Log($"主堡受到{actualDamage}伤害(原始{damage},防御减免{Defense*100}%),剩余血量{_currentHealth}");

        if (_currentHealth <= 0)
        {
            GameOver();
        }
    }

    //游戏结束处理
    private void GameOver()
    {
        Debug.Log("GameOver");
        OnBaseDestroyed?.Invoke();
        Time.timeScale = 0;
    }

    //重置主堡状态
    public void ResetCastle()
    {
        Debug.Log("重置主堡状态");

        _currentHealth = MaxHealth;
        AttackDamage = 2f;
        AttackInterval = 1f;
        AttackRange = 10f;
        Defense = 0f;
        _bulletCount = 1;

        //重置血条UI
        if (HealthBar != null)
        {
            HealthBar.SetMaxHealth(MaxHealth);
            HealthBar.SetHealth(_currentHealth);
        }
    }

    //攻击最近敌人
    public void AttackNearestEnemy()
    {
        if (_isAttacking) return;

        //在攻击范围检测所有敌人
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            AttackRange,
            _enemyLayer
            );

        if (enemies.Length == 0) return;

        Transform target = FindNearestEnemy(enemies);
        if (target == null) return;

        StartCoroutine(FireBulletsSequence(target));
    }

    //寻找最近敌人
    private Transform FindNearestEnemy(Collider2D[] enemies)
    {
        Transform nearest = null;
        float minDistance = Mathf.Infinity;
        Vector2 castlePoision = transform.position;

        foreach (Collider2D enemy in enemies)
        {
            if (enemy == null || enemy.transform == null)//检查敌人是否被销毁
            {
                continue;
            }

            float distance = Vector2.Distance(castlePoision, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = enemy.transform;
            }
        }
        return nearest;
    }
   
    //发射子弹
    private void FireBullet(Transform target)
    {
        if (BulletPrefab == null) return;

        //从对象池获取子弹
        GameObject bullet = BulletPool.GetBullet();
        bullet.transform.position = _attackPoint.position;

        //设置子弹属性和目标
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.SetTarget(target);
            bulletScript.SetDamage(AttackDamage);
        }
    }

    //子弹序列发射协程
    private IEnumerator FireBulletsSequence(Transform target)
    {
        _isAttacking = true;
        int bulletsFired = 0;

        for (int i = 0; i < _bulletCount; i++)
        {
            //检查目标是否有效
            if (target == null || !target.gameObject.activeInHierarchy || 
                Vector2.Distance(transform.position,target.position) > AttackRange * 1.2f)
            {
                break;
            }

            FireBullet(target);
            bulletsFired++;

            //等待发射间隔
            if (i < _bulletCount - 1)
            {
                yield return new WaitForSeconds(BulletSpawnInterval);
            }
        }

        _isAttacking = false;
    }

    //主堡应用奖励效果
    public void ApplyReward(WaveReward reward)
    {
        switch (reward.Type)
        {
            case WaveReward.RewardType.AttackDamage:
                if (reward.Level == 1) AttackDamage += 0.5f;
                else if (reward.Level == 2) AttackDamage += 1f;
                else if (reward .Level == 3)
                {
                    AttackDamage += 1f;
                    AttackDamage *= 1.1f;
                }
                break;
            case WaveReward.RewardType.AttackInterval:
                AttackInterval *= 1 - (0.1f * reward.Level);
                break;
            case WaveReward.RewardType.AttackRange:
                AttackRange *= 1 + (0.1f * reward.Level);
                break;
            case WaveReward.RewardType.BulletCount:
                _bulletCount += reward.Level - 1;//等级2 +1，等级3 +2
                break;
            case WaveReward.RewardType.Defense:
                Defense += 0.05f * reward.Level;
                Defense = Mathf.Clamp(Defense,0f,0.9f);//上限90%减伤
                break;
            case WaveReward.RewardType.MaxHealth:
                float oldMaxHealth = MaxHealth;
                MaxHealth *= 1 + (0.1f * reward.Level);
                _currentHealth *= MaxHealth / oldMaxHealth;//保持生命值比例
                if (HealthBar != null)
                {
                    HealthBar.SetMaxHealth(MaxHealth);
                    HealthBar.SetHealth(_currentHealth);
                }
                break;
            case WaveReward.RewardType.Heal:
                float healAmount = MaxHealth * (0.2f * reward.Level);
                _currentHealth = Mathf.Min(_currentHealth + healAmount,MaxHealth);
                if (HealthBar != null)
                {
                    HealthBar.SetHealth(_currentHealth);
                }
                break;
        }
    }
}
