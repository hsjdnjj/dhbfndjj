using Rubik_Tools;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLaunch : ManagerBase<GameLaunch>
{
    [SerializeField]
    private GameConfigManager _gameConfig;
    public GameConfigManager GameConfig=>_gameConfig;

    public bool isPause { get;set; }
    private void Start()
    {
        Init();
    }
    public override void Init()
    {
        StartCoroutine(nameof(InitI));
    }

    private IEnumerator InitI()
    {
        this.gameObject.AddComponent<UpdateManager>().Init();
        this.gameObject.AddComponent<AssetsManager>().Init();
        this.gameObject.AddComponent<AudioManager>().Init();
        this.gameObject.AddComponent<UIManager>().Init();
        this.gameObject.AddComponent<TimeManager>().Init();
        while (TimeManager.Instance.IsNetworkConnected)
        {
            yield return new WaitForSeconds(0.1f);
        }
        this.gameObject.AddComponent<DataManager>().Init();

        this.gameObject.AddComponent<GameManager>().Init();
    }
}
