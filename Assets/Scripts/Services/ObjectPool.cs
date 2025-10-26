using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component
{
    /// <summary>
    /// 对象池存储可重用对象的队列
    /// </summary>
    private readonly Queue<T> pool = new();
    /// <summary>
    /// 预制件，用于实例化新对象
    /// </summary>
    private readonly T prefab;
    /// <summary>
    /// 对象的父变换（可选）
    /// </summary>
    private readonly Transform parent;

    
    /// <summary>
    /// 初始化对象池，预先实例化一定数量的对象，并将它们存储在池中以备后用
    /// </summary>
    /// <param name="prefab"></param>
    /// <param name="initialCount"></param>
    /// <param name="parent"></param>
    public ObjectPool(T prefab, int initialCount, Transform parent = null)
    {
        // 保存预制件和父对象引用
        this.prefab = prefab;
        // 设置父对象，如果未提供则为 null
        this.parent = parent;
        // 预先实例化指定数量的对象并添加到池中
        for (int i = 0; i < initialCount; i++)
        {
            var obj = GameObject.Instantiate(prefab, parent);// 实例化对象
            obj.gameObject.SetActive(false);// 禁用对象
            pool.Enqueue(obj);// 将对象添加到池中
        }
    }
    /// <summary>
    /// 从对象池中获取一个对象。如果池中有可用对象，则返回该对象；否则，实例化一个新的对象并返回它。
    /// </summary>
    /// <returns></returns>
    public T Get()
    {
        // 如果池中有可用对象，则返回该对象
        if (pool.Count > 0)
        {
            var obj = pool.Dequeue();// 从池中取出对象
            obj.gameObject.SetActive(true);// 启用对象
            return obj;// 返回对象
        }

        var newObj = GameObject.Instantiate(prefab, parent);// 实例化新对象
        return newObj;// 返回新对象
    }

    
    /// <summary>
    /// 将对象返回到对象池中，以便后续重用。对象在返回池中之前会被禁用。
    /// </summary>
    /// <param name="obj"></param>
    public void ReturnToPool(T obj)
    {
        obj.gameObject.SetActive(false);// 禁用对象
        // 将对象添加回池中
        pool.Enqueue(obj);
    }
}