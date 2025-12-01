using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 倒水命令
public class PourWaterCommand : IGameCommand
{
    private GameModel model;
    private int fromBottleIndex;
    private int toBottleIndex;
    private List<ColorEnum> pouredWaters;

    public PourWaterCommand(GameModel model, int from, int to)
    {
        this.model = model;
        this.fromBottleIndex = from;
        this.toBottleIndex = to;
    }

    public bool CanExecute()
    {
        //目标瓶子为自身瓶子
        if (fromBottleIndex == toBottleIndex) return false;
        var fromBottle = model.bottles[fromBottleIndex];
        var toBottle = model.bottles[toBottleIndex];
        //起始瓶子为空或目标瓶子已慢
        if (fromBottle.IsEmpty || toBottle.IsFull) return false;
        //目标瓶子不为空，且起始瓶子顶部颜色不为目标瓶子顶部颜色
        if (!toBottle.IsEmpty && fromBottle.TopColor != toBottle.TopColor)
            return false;
        return true;
    }

    public bool Execute()
    {
        if (!CanExecute()) return false;
        
        //获取相应瓶子
        var fromBottle = model.bottles[fromBottleIndex];
        var toBottle = model.bottles[toBottleIndex];
        
        pouredWaters = new List<ColorEnum>();
        //重置改变水的数量
        toBottle.ReSetChangeWater();
        fromBottle.ReSetChangeWater();
        // 倒出连续的同色水
        while (CanPourMore(fromBottle, toBottle))
        {
            //起始瓶子倒出水
            var water = fromBottle.PopWater();
            //目标瓶子倒入水
            toBottle.PushWater(water);
            pouredWaters.Add(water);
        }
        //model.NotifyModelChanged();
        model.NotifyBottleChange(fromBottle,toBottle);
        return true;
    }

    public void Undo()
    {
        if (pouredWaters == null) return;

        var fromBottle = model.bottles[fromBottleIndex];
        var toBottle = model.bottles[toBottleIndex];
        toBottle.ReSetChangeWater();
        fromBottle.ReSetChangeWater();
        for (int i = pouredWaters.Count - 1; i >= 0; i--)
        {
            var water = toBottle.PopWater();
            fromBottle.PushWater(water);
        }

        //model.NotifyBottleChange(toBottle,fromBottle);
        model.NotifyBottleBack(toBottle, fromBottle);
    }

    private bool CanPourMore(BottleModel from, BottleModel to)
    {
        if (from.IsEmpty) return false;
        if (to.IsFull) return false;
        if (to.IsEmpty) return true;
        var tempBottleWater = from.GetTop;
        if (tempBottleWater.isMask) return false;
        if (tempBottleWater.colorEnum == to.TopColor)
        {
            return true;
        }
        else
        {
            return false;
        }
        //return !from.IsEmpty && !to.IsFull &&
        //       (to.IsEmpty || from.TopColor == to.TopColor);
    }
}
