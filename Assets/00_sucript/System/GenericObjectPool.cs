using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;

public class GenericObjectPool<T> where T : Component
{
    private readonly T _prefab;
    private readonly Transform _parent;

    private readonly Stack<T> _pool = new Stack<T>();
    private readonly HashSet<T> _inPool = new HashSet<T>();

    public GenericObjectPool(T prehab, Transform parent = null,int initialCapacity = 0 )
    {
        _prefab = prehab;
        _parent = parent;

        for (int i = 0; i< initialCapacity;i++)
        { 
            T instance = CreateInstance();
            Release(instance);
        }
    }

    /// <summary>
    /// objectを生成する
    /// </summary>
    /// <returns></returns>
    private T CreateInstance()
    {
        T instance = UnityEngine.GameObject.Instantiate(_prefab, _parent);
        instance.gameObject.SetActive(false);

        return instance;
    }

    /// <summary>
    /// オブジェクトをプールに返還
    /// </summary>
    /// <param name="instance"></param>
    private void Release(T instance)
    {
        if (instance == null) return;

        //二重返却防止
        if (!_inPool.Add(instance)) return;

        instance.gameObject.SetActive(false);
        instance.transform.SetParent(_parent);

        _pool.Push(instance);
    }

    /// <summary>
    /// プールからオブジェクトを取得
    /// </summary>
    /// <returns></returns>
    public T Get()
    {
        T instance;

        if (_pool.Count > 0)
        {
            instance = _pool.Pop();
            _inPool.Remove(instance);
        }
        else
        {
            instance = CreateInstance();
        }

        instance.gameObject.SetActive(true);

        return instance;
    }
}

