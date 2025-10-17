using System.Collections.Generic;
using UnityEngine;

namespace Framework.Pool
{
    public interface IPoolManager
    {
        Poolable Get(string instanceType);
        Poolable GetPrefab(string instanceType);
        void AddPrefab(Poolable prefab);
        void RemovePrefab(string instanceType);
        void RemovePrefab(Poolable prefab);
        void SendBack(Poolable poolable);
        List<Poolable> GetOutsideThePoolObjectsByType(string instanceType);
        List<Poolable> GetPooledObjectsByType(string instanceType);
        List<string> GetPooledObjectTypes();
    }
}