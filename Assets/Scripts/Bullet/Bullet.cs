using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Bullet : MonoBehaviour
{
    public float BulletDamage = 2f;
    public float BulletSpeed = 20f;

    private Transform _target;
    private Vector2 _lastTargetPosition;

    //设置子弹目标
    public void SetTarget(Transform target)
    {
        _target = target;
        if (_target != null)
        {
            _lastTargetPosition = _target.position;
        }
    }

    //设置子弹伤害
    public void SetDamage(float damage)
    {
        BulletDamage = damage;
    }

    //重置子弹状态
    public void ResetBullet()
    {
        _target = null;
        _lastTargetPosition = Vector2.zero;

        //重置物理状态
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0;
        }
    }

    void Update()
    {
        //更新目标位置
        if (_target != null && _target.gameObject.activeInHierarchy)
        {
            _lastTargetPosition = _target.position;
        }

        //向目标移动
        transform.position = Vector2.MoveTowards(
            transform.position,
            _lastTargetPosition,
            BulletSpeed * Time.deltaTime
            );

        //检查是否到达目标位置
        if (Vector2.Distance(transform.position,_lastTargetPosition) < 0.2f)
        {
            if (_target != null)
            {
                HitTarget();
            }
            gameObject.SetActive(false);
        }
    }

    //命中目标处理
    private void HitTarget()
    {
        if (_target == null) return;

        EnemyBase enemy = _target.GetComponent<EnemyBase>();
        if (enemy != null)
        {
            enemy.TakeDamage(BulletDamage);
        }
    }

    //触发器进入处理
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            EnemyBase enemy = other.GetComponent<EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(BulletDamage);
                gameObject.SetActive(false);
            }
        }
    }
}
