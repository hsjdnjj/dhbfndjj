using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolObjAutoRecycle : PoolObjBase
{
    [SerializeField]
    private float _delayRecyleTime;

    public void SetRecycleTime(float delayTime) => _delayRecyleTime = delayTime; 

    public override void Appear()
    {
        base.Appear();
        Invoke(nameof(Recycle),_delayRecyleTime);
    }


}
