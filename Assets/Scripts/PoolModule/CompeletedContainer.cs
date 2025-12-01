using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompeletedContainer : PoolObjAutoRecycle
{
    private ParticleSystem[] particleSystems;
    private ParticleSystem[] ParticleSystems
    {
        get
        {
            if (particleSystems == null)
            {
                particleSystems = this.transform.GetComponentsInChildren<ParticleSystem>();
            }
            return particleSystems;
        }
    }

    private Color tempColor = Color.white;

    public void Set(Color color)
    {
        this.transform.localPosition = Vector3.zero;
        color.a = 0.8f;
        if (tempColor != color)
        {
            foreach (var item in ParticleSystems)
            {
                var mian = item.main;
                mian.startColor = color;
                tempColor = color;
            }
        }
    }
}
