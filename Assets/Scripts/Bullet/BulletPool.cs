using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class BulletPool : MonoBehaviour
{
    public GameObject BulletPrefab;
    public int DefaultCapacity = 10;
    public int MaxPoolSize = 1000;
    public bool CollectionChecks = true;

    private ObjectPool<GameObject> _pool;

    //池状态属性
    public int ActiveCount => _pool?.CountActive ?? 0;
    public int InactiveCount => _pool?.CountInactive ?? 0;
    public int TotalCount => _pool?.CountAll ?? 0;

    private void Awake()
    {
        InitializePool();
    }

    //初始化对象池
    private void InitializePool()
    {
        _pool = new ObjectPool<GameObject>(
                    CreatePooledItem,
                    OnTakeFromPool,
                    OnReturnedToPool,
                    OnDestroyPoolObject,
                    CollectionChecks,
                    DefaultCapacity,
                    MaxPoolSize
                    );

        //预创建对象
        for (int i = 0; i < DefaultCapacity; i++)
        {
            var bullet = CreatePooledItem();
            _pool.Release(bullet);
        }
    }

    //创建池对象
    private GameObject CreatePooledItem()
    {
        if (BulletPrefab == null)
        {
            Debug.LogError("预制体未分配！");
            return new GameObject("FallbackBullet");
        }
        
        GameObject bullet = Instantiate(BulletPrefab);
        bullet.SetActive(false);

        //添加回收组件
        var returnToPool = bullet.AddComponent<BulletReturnToPool>();
        returnToPool.pool = _pool;

        return bullet;
    }

    //从池中取出对象处理
    private void OnTakeFromPool(GameObject bullet)
    {
        if (bullet ==null || ReferenceEquals(bullet,null))
        {
            Debug.LogWarning("尝试激活已销毁对象，创建新实例代替");
            bullet = CreatePooledItem();
        }
        else
        {
            bullet.SetActive(true);
        }
    }

    //对象返回池处理
    private void OnReturnedToPool(GameObject bullet)
    {
        if (bullet == null || ReferenceEquals(bullet, null)) return;
        
        bullet.SetActive(false);

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.ResetBullet();
        }
    }

    //销毁池对象处理
    private void OnDestroyPoolObject(GameObject bullet)
    {
        if (bullet != null && !ReferenceEquals(bullet ,null))
        {
            Destroy(bullet);
        }
    }

    //获取子弹对象
    public GameObject GetBullet()
    {
        return _pool.Get();
    }

}
