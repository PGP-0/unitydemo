using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

public class BulletReturnToPool : MonoBehaviour
{
    [SerializeField] private LayerMask enemyLayer;
    public ObjectPool<GameObject> pool;

    //禁用时返回对象池
    void OnDisable()
    {
        if (pool != null)
        {
            pool.Release(gameObject);
        }
    }

    //触发器进入处理
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (enemyLayer.Contains(other.gameObject.layer))
        {
            ReturnToPool();
        }
    }

    //返回对象池
    private void ReturnToPool()
    {
        if (pool != null && gameObject != null && !ReferenceEquals(gameObject ,null))
        {
            pool.Release(gameObject);
        }
    }
}

public static class LayerMaskExtensions//扩展方法
{
    //检查层级是否在掩码中
    public static bool Contains(this LayerMask mask,int layer)
    {
        return (mask.value & (1 << layer)) != 0;
    }
}
