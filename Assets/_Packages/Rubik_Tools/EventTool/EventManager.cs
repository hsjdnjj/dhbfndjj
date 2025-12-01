using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EventManager : ManagerBase<EventManager>
{
    private Dictionary<string, Action<string>> eventsDic = new();
    private Dictionary<string, Action> eventsDicNull = new();
    public override void Init()
    {
    }

    public void AddEvent(string eventName, Action<string> actionTemp)
    {
        if (eventName.IsNull() || actionTemp.IsUnityNull())
        {
            return;
        }
        if (eventsDic.ContainsKey(eventName))
        {
            eventsDic[eventName] += actionTemp;
            return;
        }
        eventsDic.Add(eventName, actionTemp);
    }

    public void AddEvent(string eventName, Action actionTemp)
    {
        if (eventName.IsNull() || actionTemp.IsUnityNull())
        {
            return;
        }
        if (eventsDicNull.ContainsKey(eventName))
        {
            eventsDicNull[eventName] += actionTemp;
            return;
        }
        eventsDicNull.Add(eventName, actionTemp);
    }
    public void RemoveEvent(string eventName, Action<string> actionTemp)
    {
        if (eventName.IsNull() || actionTemp.IsUnityNull())
        {
            return;
        }
        if (eventsDic.ContainsKey(eventName))
        {
            eventsDic[eventName] -= actionTemp;
            return;
        }
    }
    public void RemoveEvent(string eventName, Action actionTemp)
    {
        if (eventName.IsNull() || actionTemp.IsUnityNull())
        {
            return;
        }
        if (eventsDicNull.ContainsKey(eventName))
        {
            eventsDicNull[eventName] -= actionTemp;
            return;
        }
    }

    public void TriggerEvent(string eventName, string param)
    {
        if (param.IsNull() || !eventsDic.ContainsKey(eventName))
        {
            return;
        }
        eventsDic[eventName]?.Invoke(param);
    }
    public void TriggerEvent(string eventName)
    {
        if (eventName.IsNull() || !eventsDicNull.ContainsKey(eventName))
        {
            return;
        }
        eventsDicNull[eventName]?.Invoke();
    }

    public void ClearEvent(string eventName)
    {
        if (!eventsDicNull.ContainsKey(eventName))
        {

            return;
        }
        eventsDicNull[eventName] = null;
        eventsDicNull.Remove(eventName);
    }
}
