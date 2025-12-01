using Newtonsoft.Json;
using Rubik_Tools;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DailyChallengeCtrl : DataStorageBase
{
     public DailyChallengeInfo DailyChallengeInfo { get; private set; }
     public int IndexCurrent { get; private set; }
    public override void Init()
    {
        DailyChallengeInfo = ToLoad<DailyChallengeInfo>();
        var currentDate = TimeManager.Instance.NetworkTime;
        IndexCurrent = currentDate.Day;
        if (DailyChallengeInfo == null)
        {

            int daysInMonth = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);
            DailyChallengeInfo = new DailyChallengeInfo();
            for (int i = 1; i <= daysInMonth; i++)
            {
                // 计算月份第一天是星期几 (0=周日, 1=周一, ..., 6=周六)
                var data = new DateTime(currentDate.Year, currentDate.Month, i);
                int dayOfWeek = (int)data.DayOfWeek;
                DailyChallengeInfo.challengeRecords.Add(new ChallengeRecord(data, dayOfWeek));
            }
            SaveData();
        }
    }

    private void SaveData()
    {
        SaveData<DailyChallengeInfo>(DailyChallengeInfo);
    }
}

[Serializable]
public class ChallengeRecord
{
    public int year;
    public int month;
    public int day;
    public int weekDay;
    public bool isCompleted; // 挑战是否完成

    public ChallengeRecord(DateTime date, int tempW)
    {
        year = date.Year;
        month = date.Month;
        day = date.Day;
        weekDay = tempW;
        isCompleted = false;
    }
}

[Serializable]
public class DailyChallengeInfo{
    public List<ChallengeRecord> challengeRecords;
    public GameNumBase<int> recordDay;

    public GameNumBase<bool> getReward1;
    public GameNumBase<bool> getReward2;
    public GameNumBase<bool> getReward3;

    public DailyChallengeInfo()
    {
        getReward1 = getReward2 = getReward3 = new GameNumBase<bool>(false);
        recordDay = new GameNumBase<int>(0);
        challengeRecords = new List<ChallengeRecord>();

    }
}
