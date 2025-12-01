using System;
using System.Collections.Generic;
using UnityEngine;

public class BottleModel : IReference
{
    public int capacity = 4;
    public List<WaterStruct> waters = new List<WaterStruct>();
    public int index;
    public Vector3 originalPos { get; private set; }
    public bool isPouring = false;
    public bool IsEmpty => waters.Count == 0;
    public bool IsFull => waters.Count >= capacity;
    public ColorEnum TopColor
    {
        get
        {
            if (IsEmpty)
            {
                return ColorEnum.none;
            }
            else
            {
                return waters[^1].colorEnum;
            }
        }
    }
    public WaterStruct GetTop => IsEmpty ? default(WaterStruct) : waters[^1];
    public bool IsCompeleted { get; private set; }
    public int ChangeValue { get; private set; }

    public BottlePackageEnum packageEnum { get; private set; }


    /// <summary>
    /// 100看视频，4倒满指定颜色和数量的瓶子
    /// </summary>
    public OBIMInfo OBIMInfo;
    public int  num;

    public void Init(BottleData @bottle)
    {
        isPouring = false;
        SetPackageState(BottlePackageEnum.Unpackage);
        IsCompeleted = false;
        originalPos = @bottle.P.GetPos();
        index = @bottle.Id;
        waters.Clear();
        OBIMInfo = new OBIMInfo();
        if (@bottle.OBIM.Count > 0)
        {
            OBIMInfo.Id = @bottle.OBIM[0].Id;
            if (@bottle.OBIM[0].Obj != null)
            {
                OBIMInfo.num = @bottle.OBIM[0].Obj.Num;
                OBIMInfo.color = @bottle.OBIM[0].Obj.CI.GetEnumFromIndex();
            }
        }
        else
        {
            OBIMInfo.Id = 0;
        }

        foreach (var item in @bottle.C)
        {
            if (item.LP != null && item.BIM!=null)
            {
                waters.Add(new WaterStruct(item.BIM.CI.GetEnumFromIndex(), item.BIM.Id==2));
            }
        }
    }

    public bool SetCopeleted() => IsCompeleted = true;
    public void SetPackageState(BottlePackageEnum bottlePackageEnum)
    {
        if (bottlePackageEnum != packageEnum)
        {
            packageEnum = bottlePackageEnum;
        }
    }

    public void ReSetChangeWater() => ChangeValue = 0;
    public ColorEnum PopWater()
    {
        ChangeValue--;
        var tempwater = GetTop;
        waters.RemoveAt(waters.Count - 1);
        return tempwater.colorEnum;
    }

    public void PushWater(ColorEnum colorEnum)
    {
        ChangeValue++;
        waters.Add(new WaterStruct(colorEnum,false));
    }



    public void Clear()
    {

    }

    public void Init()
    {
        SetPackageState(BottlePackageEnum.Unpackage);
        IsCompeleted = false;
        waters.Clear();
        OBIMInfo = new OBIMInfo();
    }

    public void StartPouring()
    {
        isPouring = true;
    }

    public void PouringEnd()
    {
        isPouring = false;
    }

    public int GetColorNum()
    {
        if (OBIMInfo.Id == 4)
        {
            return 0;
        }
        if (waters.Count <2)
        {
            return waters.Count;
        }
        int n= 1;
        WaterStruct tempWater = waters[0];

        for (int i = 1; i < waters.Count; i++)
        {
            if (waters[i].colorEnum != tempWater.colorEnum)
            {
                tempWater = waters[i];
                n++;
            }
        }
        return n;
    }
}
