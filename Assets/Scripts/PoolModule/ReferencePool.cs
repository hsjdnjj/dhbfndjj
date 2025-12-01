using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReferencePool : ManagerBase<ReferencePool>
{
    private readonly Dictionary<Type, Queue<IReference>> _pools = new Dictionary<Type, Queue<IReference>>();
    public override void Init()
    {

    }

    public T Get<T>() where T : class, IReference, new()
    {
        Type type = typeof(T);
        if (_pools.TryGetValue(type, out Queue<IReference> queue) && queue.Count > 0)
        {
            return (T)queue.Dequeue();
        }

        return new T();
    }

    public void Release<T>(T reference) where T : class, IReference
    {
        if (reference == null) return;

        Type type = typeof(T);
        if (!_pools.TryGetValue(type, out Queue<IReference> queue))
        {
            queue = new Queue<IReference>();
            _pools.Add(type, queue);
        }
    }

    public void Clear<T>() where T : class, IReference
    {
        Type type = typeof(T);
        if (_pools.TryGetValue(type, out Queue<IReference> queue))
        {
            queue.Clear();
        }
    }

    public void ClearAll()
    {
        foreach (var queue in _pools.Values)
        {
            queue.Clear();
        }
        _pools.Clear();
    }
}

public interface IReference
{

    void Init();
    void Clear();
}