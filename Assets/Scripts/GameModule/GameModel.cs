using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameModel
{
    public List<BottleModel> bottles = new List<BottleModel>();
    public bool isGameCompleted = false;

    public List<BagModel> bagModels = new List<BagModel>();
    private  List<ColorEnum> bagList =new List<ColorEnum>();
    public event Action<BottleModel, BottleModel> OnBottleModelPour;
    public event Action<BottleModel, BottleModel> OnBottleModelBack;
    public event Action<BottleModel> OnBottleCompleted; //一瓶水收集进入袋子
    public event Action<BottleModel> OnBottleSeal; //一瓶水收集满封口
    private Dictionary<ColorEnum, int> colorNum = new Dictionary<ColorEnum, int>();
    /// <summary>
    /// 当前袋子的索引
    /// </summary>
    private int bagIndex;

    public void Init()
    {
        if (bottles.Count > 0) {
            foreach (var item in bottles)
            {
                ReferencePool.Instance.Release<BottleModel>(item);
            }
        }
        if (bagModels.Count > 0)
        {
            foreach (var item in bagModels)
            {
                ReferencePool.Instance.Release<BagModel>(item);
            }
        }

        bagIndex = 0;
    }

    public void AddBottleModel(BottleModel bottle) => bottles.Add(bottle);
    public void AddBagModel(BagModel bag) => bagModels.Add(bag);

    public void SetBagList()
    {
        bagList.Clear();
        colorNum.Clear();
        foreach (var item in bottles)
        {
            foreach (var item2 in item.waters)
            {
                if (colorNum.ContainsKey(item2.colorEnum))
                {
                    colorNum[item2.colorEnum]++;
                }
                else
                {
                    colorNum.Add(item2.colorEnum,1);
                }
            }
        }
        foreach (var item in colorNum)
        {
            int tempNum = (int)(item.Value *0.25f);
            for (int i = 0; i < tempNum; i++)
            {
                bagList.Add(item.Key);
            }
        }
        bagList.ShuffleList<ColorEnum>(3);
    }

    /// <summary>
    /// 获取袋子索引，如没有空袋子则返回-1
    /// </summary>
    /// <returns></returns>
    public BagModel  NewBags()
    {
        foreach (var item in bagModels)
        {
            if (item.bagStateEnum == BagStateEnum.Unlocked)
            {
                if (bagIndex >= bagList.Count)
                {
                    EventManager.Instance.TriggerEvent(EventNameStr.GameCommonVictory);
                    return default;
                }
                item.SetColor(bagList[bagIndex]);
                bagIndex++;
                return item;
            }
        }
        return default;
    }

    public void NotifyBottleCompleted(BottleModel bottleModel)
    {
        OnBottleCompleted?.Invoke(bottleModel);
    }

    public void NotifyBottleSeal(BottleModel bottleModel)
    {
        OnBottleSeal?.Invoke(bottleModel);
    }

    /// <summary>
    /// 倒水
    /// </summary>
    /// <param name="bottleFrom">倒水的瓶子</param>
    /// <param name="bottleTo">接水的瓶子</param>
    public void NotifyBottleChange(BottleModel bottleFrom,BottleModel bottleTo)
    {
        OnBottleModelPour?.Invoke(bottleFrom, bottleTo);
    }

    public void NotifyBottleBack(BottleModel bottleFrom, BottleModel bottleTo)
    {
        OnBottleModelBack?.Invoke(bottleFrom, bottleTo);
    }
    /// <summary>
    /// 获得可以打包的袋子
    /// </summary>
    /// <param name="bottle"></param>
    /// <returns></returns>
    public BagModel GetRightBag(BottleModel bottle)
    {
        foreach (var item in bagModels)
        {
            if (bottle.TopColor == item.color && item.bagStateEnum == BagStateEnum.Available)
            {
                return item;
            }
        }
        return default;
    }

    public void Clear()
    {
        bagIndex = 0;
        ReferencePool.Instance.Clear<BottleModel>();
        ReferencePool.Instance.Clear<BagModel>();
        bagList.Clear();
        bottles.Clear();
        bagModels.Clear();
    }
}

public struct WaterStruct
{
    /// <summary>
    /// 水的颜色
    /// </summary>
    public ColorEnum colorEnum;

    /// <summary>
    /// 是否被遮挡
    /// </summary>
    public bool isMask;

    public WaterStruct(ColorEnum tempColor,bool tempMask)
    {

        colorEnum = tempColor;
        isMask = tempMask;
    }

    public ColorEnum GetColorEnum()
    {
        return isMask ? ColorEnum.black : colorEnum;
    }

    public void ChangeMask(bool tempMask)
    {
        isMask = tempMask;
    }
}
