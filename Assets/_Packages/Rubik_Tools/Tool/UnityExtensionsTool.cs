using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;

public static class UnityExtensionsTool
{
    public static T GetObComponent<T>(this Transform tempTr) where T : Component
    {
        if (tempTr.IsUnityNull())
        {
            Debug.LogError("tempTr cannot be null");
            return null;
        }
        if (tempTr.TryGetComponent<T>(out T item))
        {
            return item;
        }
        return tempTr.AddComponent<T>();
    }
}
