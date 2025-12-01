using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CameraAdapter 
{
    private const float designResolutionWidth = 1080;
    private const float designResolutionHeight = 1920;
    private static float designResolution;

    public static void Init()
    {
        designResolution = designResolutionHeight / designResolutionWidth;

    }

    private static void AdjustCamera()
    {
        float TrueScale   = Screen.height * 1.0f / Screen.width;
        GameLaunch.Instance.GameConfig.MainCamera.orthographicSize = GameLaunch.Instance.GameConfig.MainCamera.orthographicSize / designResolution * TrueScale;
    }

}
