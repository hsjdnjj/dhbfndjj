using Rubik_Tools;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameController
{
    private GameModel model;
    private Stack<IGameCommand> commandHistory = new Stack<IGameCommand>();
    public int GetCommandHistoryNUm => commandHistory.Count;

    public GameController(GameModel model)
    {
        this.model = model;
        EventManager.Instance.AddEvent(EventNameStr.CheckCollectWater, CheckCollectWater);
    }

    public  bool TryPourWater(int fromBottle, int toBottle)
    {
        var command = new PourWaterCommand(model, fromBottle, toBottle);

        if (command.Execute())
        {
            if (model.bottles[toBottle].IsFull && IsBottleCompleted(model.bottles[toBottle]))
            {
                commandHistory.Clear();
            }
            else
            {
                commandHistory.Push(command);
            }
            UIManager.GetPanel_Name(nameof(GamePanel)).InvokeMethod(MethodNameStr.ChangeInterctable, commandHistory.Count);
            return true;
        }

        return false;
    }

    /// <summary>
    /// 前后点击的瓶子是否是同一个瓶子
    /// </summary>
    /// <returns></returns>
    public bool ISSameBottle(int fromBottle, int toBottle)
    {
        return fromBottle == toBottle;
    }

    /// <summary>
    /// 回退操作
    /// </summary>
    public void UndoLastCommand()
    {
        if (commandHistory.Count > 0)
        {
            var command = commandHistory.Pop();
            command.Undo();
            UIManager.GetPanel_Name(nameof(GamePanel)).InvokeMethod(MethodNameStr.ChangeInterctable, commandHistory.Count);
        }
    }

    public void CheckCollectWater()
    {
        // 检查每个瓶子是否完成
        for (int i = 0; i < model.bottles.Count; i++)
        {
            var bottle = model.bottles[i];
            if (bottle.IsFull && IsBottleCompleted(bottle) && !bottle.isPouring)
            {
                if (bottle.packageEnum == BottlePackageEnum.Unpackage)
                {
                    model.NotifyBottleSeal(bottle);
                    bottle.SetCopeleted();
                }
                else if (bottle.packageEnum == BottlePackageEnum.Packed)
                {
                    model.NotifyBottleCompleted(bottle);
                }
            }
        }
    }


    private bool IsBottleCompleted(BottleModel bottle)
    {
        if (bottle.IsEmpty) return false;
        var topColor = bottle.TopColor;
        foreach (var item in bottle.waters)
        {
            if (item.isMask)
            {
                return false;
            }
        }
        return bottle.waters.All(water => water.colorEnum == topColor);
    }

    /// <summary>
    /// 清空倒水命令
    /// </summary>
    private void ClearCommandWater(BottleModel bottleModel)
    {

        if (bottleModel.IsFull && !IsBottleCompleted(bottleModel))
        {
            commandHistory.Pop();
            UIManager.GetPanel_Name(nameof(GamePanel)).InvokeMethod(MethodNameStr.ChangeInterctable, commandHistory.Count); 
        }
    }

    public void ClearAllCommand()
    {
        commandHistory.Clear();
        UIManager.GetPanel_Name(nameof(GamePanel)).InvokeMethod(MethodNameStr.ChangeInterctable,0);
    }

    public bool CanRemoveWenHao(BottleModel bottle)
    {
        if (bottle.GetTop.isMask)
        {
            return true;
        }
        return false;
    }
}
