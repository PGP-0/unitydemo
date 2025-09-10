using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBehavior : EnemyBase
{
    [Header("Boss属性")]
    public float HealthMultiplier = 5f;
    public float DamageMultiplier = 5f;
    public float SizeMultiplier = 2.2f;

    protected override void Start()
    {
        //增强Boss属性
        MaxHealth *= HealthMultiplier;
        AttackDamage *= DamageMultiplier;
        transform.localScale *= SizeMultiplier;

        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void Die()
    {
        base.Die();
    }
}
