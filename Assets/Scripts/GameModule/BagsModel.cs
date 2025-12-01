using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BagModel : IReference
{
    public ColorEnum color;
    public int index;

    public BagStateEnum bagStateEnum { get; private set; }
    public Action<BagStateEnum> StateChange;

    public void SetColor(ColorEnum colorEnum)
    {
        color = colorEnum;
        SetStateChange(BagStateEnum.IsSet);
    }

    public void Collect()
    {
        //isAvailable = false;
    }

    public void Reset(Action<BagStateEnum> StateChangeTemp)
    {
        color = ColorEnum.none;
        StateChange = null;
        SetStateChange(BagStateEnum.Locked);
        StateChange += StateChangeTemp;
    }


    public void Init()
    {
    }
    public void Init(int indexTemp, Action<BagStateEnum> StateChangeTemp)
    {
        index = indexTemp;
        Reset(StateChangeTemp);
    }

    public void Clear()
    {

    }

    public void SetStateChange(BagStateEnum bagState)
    {
        if (bagState != bagStateEnum)
        {
            bagStateEnum = bagState;
            StateChange?.Invoke(bagState);
        }
    }
}

public enum BagStateEnum
{
    Locked,
    Unlocked,
    IsSet,
    Showing,
    Available,
    Packing,
    Packed
}
