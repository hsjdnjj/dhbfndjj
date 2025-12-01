using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateManager : ManagerBase<UpdateManager>
{
    // ????洢???????????????
    private List<IUpdatable> updatableObjects = new List<IUpdatable>();

    // ?洢??????????
    private List<IUpdatable> toRemove = new List<IUpdatable>();
    public override void Init()
    {
        updatableObjects.Clear();
    }

    // ???????????
    private void Update()
    {
        // ??????????????IUpdatable????????????OnUpdate????
        foreach (var updatable in updatableObjects)
        {
            updatable.OnUpdate();
        }

        // ??????д?????????
        foreach (var item in toRemove)
        {
            updatableObjects.Remove(item);
        }

        // ????????б?
        toRemove.Clear();
    }

    // ???IUpdatable????
    public void Register(IUpdatable updatable)
    {
        if (!updatableObjects.Contains(updatable))
        {
            updatableObjects.Add(updatable);
        }
    }

    // ???IUpdatable????
    public void Unregister(IUpdatable updatable)
    {
        // ???????????????????б?
        if (updatableObjects.Contains(updatable) && !toRemove.Contains(updatable))
        {
            toRemove.Add(updatable);
        }
    }
}

public interface IUpdatable
{
    void OnUpdate();
}
