using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("敌人基本属性")]
    public float MoveSpeed = 1f;
    public float MaxHealth = 10f;
    public float AttackDamage = 2f;
    public float AttackInterval = 1f;

    protected float _currentHealth;
    protected bool _isAttacking = false;//是否正在攻击
    protected float _attackTimer = 0f;//攻击计时器
    protected Transform _castleTarget;
    protected SpriteRenderer _spriteRenderer;
    private Vector2 _previousPosition;

    //受到伤害
    public virtual void TakeDamage(float damage)
    {
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    //死亡处理
    protected virtual void Die()
    {
        Destroy(gameObject);
        SpawnManager.Instance?.DecreaseEnemyCount();
    }

    //攻击主堡
    protected virtual void EnemyAttack()
    {
        if (_castleTarget != null)
        {
            MainCastleBehavior mainCastleBehavior = _castleTarget.GetComponent<MainCastleBehavior>();
            if (mainCastleBehavior != null)
            {
                mainCastleBehavior.TakeDamage(AttackDamage);
            }
        }
    }

    //碰撞进入处理
    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Castle"))
        {
            _isAttacking = true;
            _attackTimer = AttackInterval;//立刻攻击一次
        }
    }

    //碰撞退出处理
    protected virtual void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Castle"))
        {
            _isAttacking = false;
        }
    }

    //根据移动方向翻转精灵
    protected virtual void UpdateSpriteDirection(Vector2 previousPosition)
    {
        if (_spriteRenderer == null) return;

        float moveDirection = transform.position.x - previousPosition.x;

        if (moveDirection < 0)
        {
            _spriteRenderer.flipX = true;
        }
        else if (moveDirection > 0)
        {
            _spriteRenderer.flipX = false;
        }
    }

    protected virtual void Start()
    {
        _currentHealth = MaxHealth;
        _castleTarget = GameObject.FindGameObjectWithTag("Castle").transform;//在敌人生成时执行一次，获得主堡位置。
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    protected virtual void Update()
    {
        Vector2 previousPosition = transform.position;
        
        transform.position = Vector2.MoveTowards(
            transform.position,_castleTarget.position,
            MoveSpeed * Time.deltaTime
            );//每帧向主堡移动

        UpdateSpriteDirection(previousPosition);

        //攻击处理
        if (_isAttacking)
        {
            _attackTimer += Time.deltaTime;
            if (_attackTimer > AttackInterval)
            {
                EnemyAttack();
                _attackTimer = 0f;
            }
        }
    }
}
