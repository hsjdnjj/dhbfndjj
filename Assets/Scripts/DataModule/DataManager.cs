using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : ManagerBase<DataManager>
{
    public PlayerResourceDataCtrl PlayerResourceDataCtrl { get; private set; }
    public DailyChallengeCtrl DailyChallengeCtrl { get; private set; }

    public JsonDataCtrl JsonDataCtrl { get; private set; }
    public bool LoadCompleted { get; private set; }

    public List<LevelConfig> LevelConfigs { get; private set; }

    public override void Init()
    {
        PlayerResourceDataCtrl = new PlayerResourceDataCtrl();
        PlayerResourceDataCtrl.Init();
        DailyChallengeCtrl = new DailyChallengeCtrl();
        DailyChallengeCtrl.Init();

        JsonDataCtrl = new JsonDataCtrl();
        LevelConfigs = JsonDataCtrl.ReadJsonInfoList<LevelConfig>(StrConstants.Prefabs.LevelConfig);
        LoadCompleted = true;
    }
}
