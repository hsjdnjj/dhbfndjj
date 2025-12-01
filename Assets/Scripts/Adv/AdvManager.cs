using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AdvManager 
{
    public static void ShowReward(Action<bool> rewardAction)
    {
        rewardAction?.Invoke(true);
    }

    public static void ShowBanner()
    {

    }

    public static void ShowInterstitial()
    {

    }
}
