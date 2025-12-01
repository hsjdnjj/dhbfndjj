using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerResourceDataCtrl:DataStorageBase
{
    private PlayerResourceData _playerResourceData;
    public PlayerResourceData PlayerResourceData=>_playerResourceData;
    public int level => PlayerResourceData.gameLevel.Value;
    public int coin => PlayerResourceData.coin.Value;

    public override void Init()
    {
        _playerResourceData = ToLoad<PlayerResourceData>();
        if (_playerResourceData.IsUnityNull())
        {
            _playerResourceData = new PlayerResourceData();
            SaveData();
        }
    }

    public void ChangeCoin(int coinNum)
    {
        _playerResourceData.coin.Value += coinNum;
        if (_playerResourceData.coin.Value > 999999)
        {
            _playerResourceData.coin.Value = 999999;
        }
        SaveData();
    }


    public void ChangeGameLevel(int levelNum)
    {
        if (level >= GameLaunch.Instance.GameConfig.MaxLevel)
        {
            return;
        }
        _playerResourceData.gameLevel.Value += levelNum;
        SaveData();
    }

    public void ChangeItemCount(int itemCount,ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.Back:
                _playerResourceData.backItemCount.Value += itemCount;
                if (_playerResourceData.coin.Value > 999)
                {
                    _playerResourceData.coin.Value = 999;
                }
                break;
            case ItemType.Resort:
                _playerResourceData.reSortItemCount.Value += itemCount;
                if (_playerResourceData.coin.Value > 999)
                {
                    _playerResourceData.coin.Value = 999;
                }
                break;
            case ItemType.AddBottle:
                _playerResourceData.addBottleItemCount.Value += itemCount;
                if (_playerResourceData.coin.Value > 999)
                {
                    _playerResourceData.coin.Value = 999;
                }
                break;
        }
        SaveData();
    }
    public void ChangeGameLevel()
    {
        if (level >= GameLaunch.Instance.GameConfig.MaxLevel)
        {
            return;
        }
        _playerResourceData.gameLevel.Value ++;
        SaveData();
    }
    public void SetGameLevel(int levelNum)
    {
        _playerResourceData.gameLevel.Value = levelNum;
        SaveData();
    }
    public void ChangeIsLastFail(bool isFail)
    {
        _playerResourceData.isLastFail.Value = isFail;
        SaveData();
    }


    private void SaveData()
    {
        SaveData<PlayerResourceData>(_playerResourceData);
    }
}

/// <summary>
/// 玩家的资源，比如：金币
/// </summary>
public class PlayerResourceData
{
    public GameNumBase<int> coin;
    public GameNumBase<int> gameLevel;
    //撤销道具数量
    public GameNumBase<int> backItemCount;
    //打乱颜色道具数量
    public GameNumBase<int> reSortItemCount;
    //添加瓶子道具数量
    public GameNumBase<int> addBottleItemCount;
    
    /// <summary>
    /// 上一关是不是失败
    /// </summary>
    public GameNumBase<bool> isLastFail;
    public PlayerResourceData()
    {
        coin = new GameNumBase<int>(0);
        gameLevel = new GameNumBase<int>(1);
        backItemCount = new GameNumBase<int>(10);
        reSortItemCount = new GameNumBase<int>(10);
        addBottleItemCount = new GameNumBase<int>(10);
        isLastFail = new GameNumBase<bool>(false);
    }
}

public enum ItemType
{
    Back,
    Resort,
    AddBottle,
}
