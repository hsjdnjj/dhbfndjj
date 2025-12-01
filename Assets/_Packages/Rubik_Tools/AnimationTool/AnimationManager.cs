using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class AnimationManager : ManagerBase<AnimationManager>
{
    public override void Init()
    {
    }

    public void ActiveAnimation(Animation animationTemp,string animationName)
    {
        animationTemp.Play(animationName);
        animationTemp.enabled = true;
    }
    public void ActiveAnimator(Animator animationTemp, int animationHash)
    {
        animationTemp.CrossFade(animationHash, 0.5f);
    }

    public void ActiveAnimator(Animator animationTemp, string animationName)
    {
        animationTemp.CrossFade(animationName, 0.5f);
    }
    public void StopAnimation(Animation animationTemp, string animationName)
    {
        animationTemp.Stop();
        animationTemp.enabled = false;
    }  

    /// <summary>
    /// 倒播动画
    /// </summary>
    /// <param name="animationTemp"></param>
    /// <param name="animationName"></param>
    public void ActiveAnimation_Reverse(Animation animationTemp, string animationName)
    {
        animationTemp[animationName].speed = -1;
        animationTemp[animationName].time = animationTemp[animationName].length;
        animationTemp.Play(animationName);
        animationTemp.enabled = true;
    }

    /// <summary>
    /// 正播动画
    /// </summary>
    /// <param name="animationTemp"></param>
    /// <param name="animationName"></param>
    public void ActiveAnimation_Sequential(Animation animationTemp, string animationName)
    {
        animationTemp[animationName].speed = 1;
        animationTemp[animationName].time = 0;
        animationTemp.Play(animationName);
        animationTemp.enabled = true;
    }

    public void StopAnimation(Animation animationTemp)
    {
        animationTemp.Stop();
    }
}
