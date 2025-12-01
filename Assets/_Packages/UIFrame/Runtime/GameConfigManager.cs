using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName ="GameConfigManager",menuName = "ScriptableObject/GameConfigManager",order =0)]
public class GameConfigManager : ScriptableObject
{

    private Camera _mainCamera;
    private Camera _uiCamera;
    private const string _uiCameraPath = "UICamera";

    [SerializeField]
    private LoadResourceType _resourceType;
    public LoadResourceType ResourceType =>_resourceType;

    [SerializeField]
    private int version;
    public int Version => version;

    [SerializeField]
    private int maxLevel;
    public int MaxLevel => maxLevel;

    public Camera MainCamera
    {
        get
        {
            if (_mainCamera.IsNull<Camera>())
            {
                _mainCamera = Camera.main;
            }
            return _mainCamera;
        }
    }

    public Camera UiCamera
    {
        get
        {
            if (_uiCamera.IsNull<Camera>())
            {
                _uiCamera = GameObject.Find(_uiCameraPath).GetComponent<Camera>();
            }
            return _uiCamera;
        }
    }
}


public enum LoadResourceType
{
    Resource,
    AB,
}

public enum VibType
{
    WeiChatVib,
    AppVib,
}

public enum ColorEnum
{
    none = -1,
    yellow = 1,
    red = 2,
    green = 3,
    blue = 4,
    orange = 5,
    light_blue = 6,
    grey = 7,
    purple = 8,
    black = 9,
}