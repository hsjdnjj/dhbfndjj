using DG.Tweening;
using Rubik_Tools;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private GameModel gameModel;
    private GameController gameController;

    [SerializeField]
    private List<BottleView> bottleViews = new List<BottleView>();
    [SerializeField]
    private List<BagView> bagViews = new List<BagView>();

    private BottleView selectedBottle;

    private BottleModel tempBottlemodel;
    private EnvironmentView environment;
    private bool isGaming;
    private int pouringNum;

    private int PouringNum
    {
        get
        {
            return pouringNum;
        }
        set {
            if (pouringNum >0 && value <= 0)
            {
                EventManager.Instance.TriggerEvent(EventNameStr.BackPopEnable);

            }
            if (pouringNum <= 0 && value >0)
            {
                EventManager.Instance.TriggerEvent(EventNameStr.BackPopUnenable);
            }
            pouringNum = value;
        }
    }

    public void Init()
    {
        environment = Instantiate<EnvironmentView>
            (AssetsManager.Instance.LoadAssetImmediate<EnvironmentView>(StrConstants.Prefabs.EnvironmentPath));
        gameModel = new GameModel();
        gameController = new GameController(gameModel);
        EventManager.Instance.AddEvent(EventNameStr.GameStart, StartGame);
        EventManager.Instance.AddEvent(EventNameStr.GameStartChallenge, ChallengeGame);
        EventManager.Instance.AddEvent(EventNameStr.BackHomeEvent, BackHomeEvent);
        EventManager.Instance.AddEvent(EventNameStr.BackPopUpEvent, BackPopUpEvent);
        EventManager.Instance.AddEvent(EventNameStr.AddNewEmptyBottle, AddNewEmptyBottle);
        EventManager.Instance.AddEvent(EventNameStr.RandomPopUp, RandomPopUp);
        EventManager.Instance.AddEvent(EventNameStr.CreatBag, CreatBagEvent);
        
        gameModel.OnBottleModelPour += OnBottleModelPour;
        gameModel.OnBottleCompleted += OnBottleCompleted;
        gameModel.OnBottleSeal += OnBottleSeal;
        gameModel.OnBottleModelBack += OnBottleModelBack;
        environment.Init();

    }

    private async void StartGame()
    {
        BackHomeEvent();
        pouringNum = 0;
        await UniTask.Delay(3);
        CreateLevelModel();
        await UniTask.Delay(3);
        UIManager.HidePanel(nameof(MainPanel));
        UIManager.ShowPanel(nameof(GamePanel));
        GameLaunch.Instance. isPause = false;
        UIManager.GetPanel_Name(nameof(GamePanel)).InvokeMethod(MethodNameStr.ActiveAddPopUp, false);
    }

    private void ChallengeGame()
    {

    }
    private async  void CreateLevelModel()
    {
        environment.SetCommonPos();
        gameModel.Init();
        int tempLevel = DataManager.Instance.PlayerResourceDataCtrl.level;
        //????
        LevelData levelData = DataManager.Instance.JsonDataCtrl.ReadJsonInfo<LevelData>($"{StrConstants.Prefabs.LevelDataPath}{tempLevel}{StrConstants.Identifier.Dian}{Suffix.Txt}");

        foreach (var item in levelData.B)
        {
            tempBottlemodel = ReferencePool.Instance.Get<BottleModel>();
            BottleView bottleView = PoolManager.Get(environment.commonTr, item.P.GetPos(), StrConstants.Prefabs.BottlePath) as BottleView;
            tempBottlemodel.Init(item);
            bottleView.Initialize(tempBottlemodel, OnBottleClicked);
            bottleViews.Add(bottleView);
            gameModel.AddBottleModel(tempBottlemodel);
        }
        await UniTask.Delay(3);
        isGaming = true;
        CreatBags(tempLevel);
        environment.ShowCommonVis();
    }

    private void CreatBags(int level)
    {
        gameModel.SetBagList();
        for (int i = 0; i < 4; i++)
        {
            var bagModel = ReferencePool.Instance.Get<BagModel>();
            var viewTemp = PoolManager.Get(environment.commonTr, new Vector3(-9 + i * 6, 27.5f, 0), StrConstants.Prefabs.BagViewPath)as BagView;
            bagModel.Init(i, viewTemp.StateChange);
            viewTemp.Init(bagModel);
            viewTemp.OnBagClicked += OnBagClick;
            bagViews.Add(viewTemp);
            gameModel.AddBagModel(bagModel);
            if (i < 2) bagModel.SetStateChange(BagStateEnum.Unlocked);
        }

        for (int i = 0; i < 2; i++)
        {
            CreatBag();
        }
    }

    private bool CreatBag()
    {
        var tempBagModel = gameModel.NewBags();
        if (tempBagModel == default )
        {
            return false;
        }
        tempBagModel.SetStateChange(BagStateEnum.Showing);
        return true;
    }

    private void CreatBagEvent()
    {
        var tempBagModel = gameModel.NewBags();
        if (tempBagModel == default)
        {
            Invoke(nameof(ShowGameComplete),0.3f);
            return ;
        }
        tempBagModel.SetStateChange(BagStateEnum.Showing);
        UIManager.GetPanel_Name(nameof(GamePanel)).InvokeMethod(MethodNameStr.ActiveAddPopUp, true);
    }

    private LevelConfig GetLevelConfig(int level)
    {
        foreach (var item in DataManager.Instance.LevelConfigs)
        {
            if (item.Id == level)
            {
                return item;
            }
        }
        Debug.LogError($"{nameof(GetLevelConfig)} Error");
        return default;
    }

    private  void ShowGameComplete()
    {
        if (!isGaming)
        {
            return;
        }
        foreach (var item in gameModel.bottles)
        {
            if (item.packageEnum != BottlePackageEnum.InBag && !item.IsEmpty)
            {
                return;
            }
        }
        isGaming = false;
        UIManager.ShowPanel(nameof(VictoryPanel),50);
        DataManager.Instance.PlayerResourceDataCtrl.ChangeGameLevel();
    }

    private void OnBottleClicked(BottleView clickedBottle)
    {
        VibratorManager.Trigger(HapticTypes.Selection);
        if (clickedBottle.usingRandomPopUp)
        {
            if (clickedBottle.BottleModel.GetColorNum() <2 || clickedBottle.liquids.Count < 2)
            {
                return;
            }
            //var tempList = ListRandomSort(clickedBottle.BottleModel.waters);
            //for (int i = 0; i < tempList.Count; i++)
            //{
            //    var isMaskTemp = clickedBottle.BottleModel.waters[i].isMask;
            //    clickedBottle.BottleModel.waters[i] = new WaterStruct(tempList[i].colorEnum,isMaskTemp);
            //}
            //ListRandomSort(clickedBottle.BottleModel.waters);
            ListRandomSort(clickedBottle);
            clickedBottle.ShowRandomEffect();
            RandomPopUpCompeleted(clickedBottle);
            AudioManager.Instance.PlaySFX(StrConstants.AudioClipPath.Random);
            return;
        }
        if (clickedBottle.BottleModel.OBIMInfo.Id != 0)
        {
            if (clickedBottle.BottleModel.OBIMInfo.Id == 100)
            {
                AdvManager.ShowReward((item) => {
                    if (item)
                    {
                        if (clickedBottle.BottleModel.OBIMInfo.Id == 100)
                        {
                            clickedBottle.BottleModel.OBIMInfo.Id = 0;
                            clickedBottle.UnlockedAnimation();
                        }
                    }
                });
            }
        }
        else
        {
            if (selectedBottle == null)
            {
                // ??????????
                if (!clickedBottle.BottleModel.IsEmpty)
                {
                    SetBottle(clickedBottle);
                    AudioManager.Instance.PlaySFX(StrConstants.AudioClipPath.SelectCup);
                }
            }
            else
            {
                if (gameController.TryPourWater(selectedBottle.BottleIndex, clickedBottle.BottleIndex))
                {
                    // ??????
                    SetBottleNull();
                }
                else
                {
                    if (gameController.ISSameBottle(selectedBottle.BottleIndex, clickedBottle.BottleIndex))
                    {
                        SetBottleNull();
                    }
                    else
                    {
                        SetBottleNull();
                        SetBottle(clickedBottle);
                        AudioManager.Instance.PlaySFX(StrConstants.AudioClipPath.SelectCup);
                    }
                }

            }
        }
    }

    private void OnBagClick(BagView bagView)
    {
        bagView.bagModel.SetStateChange(BagStateEnum.Unlocked);
        if (!CreatBag())
        {
            bagView.bagModel.color = ColorEnum.yellow;
            bagView.bagModel.SetStateChange(BagStateEnum.IsSet);
            bagView.bagModel.SetStateChange(BagStateEnum.Showing);
        }
    }

    /// <summary>
    /// ??????
    /// </summary>
    private void SetBottleNull()
    {
        if (selectedBottle == null)
        {
            return;
        }
        selectedBottle.SetSelected(false);
        selectedBottle = null;
    }

    /// <summary>
    /// ???????????
    /// </summary>
    /// <param name="clickedBottle"></param>
    private void SetBottle(BottleView clickedBottle)
    {
        selectedBottle = clickedBottle;
        selectedBottle.SetSelected(true);
    }

    private async void OnBottleSeal(BottleModel bottleModel)
    {
        if (bottleModel.packageEnum != BottlePackageEnum.Unpackage) return;
        bottleModel.SetPackageState(BottlePackageEnum.Packing);
        bottleViews[bottleModel.index].ShowCompeletedAniamtion();
        await UniTask.Delay(1100);
        bottleModel.SetPackageState(BottlePackageEnum.Packed);
        OnBottleCompleted(bottleModel);
    }

    private void OnBottleCompleted(BottleModel bottleModel)
    {
        if (bottleModel.packageEnum != BottlePackageEnum.Packed) return;
        var bagModle = gameModel.GetRightBag(bottleModel);
        if (bagModle != default)
        {
            bagModle.SetStateChange(BagStateEnum.Packing);
            bottleModel.SetPackageState(BottlePackageEnum.EnteringBag);
            var bagView = bagViews[bagModle.index];
            bottleViews[bottleModel.index].JumpToBag(bagView.transform.position);
            RemoveBottleMaskNum(bottleModel.TopColor);
            //await UniTask.Delay(400);
            //gameController.CheckCollectWater();
        }
    }


    private void OnBottleModelBack(BottleModel fromBottle, BottleModel toBottle)
    {
        var fromView = bottleViews[fromBottle.index];
        if (fromView.liquids.Count>0)
        {
            var toView = bottleViews[toBottle.index];
            toView.BackPopUp(fromView.liquids.Peek().Color);
            fromView.BackPopUp(fromView.liquids.Peek().Color);
        }
    }

    private async  void OnBottleModelPour(BottleModel fromBottle,BottleModel toBottle)
    {
        PouringNum++;
        fromBottle.StartPouring();
        toBottle.StartPouring();
        var fromView = bottleViews[fromBottle.index];
        fromView.AddSpriteLayerSort(true);
        var toView = bottleViews[toBottle.index];
        var rotationIndex = toView.transform.position.x < fromView.transform.position.x ? 1 : -1;
        var fillOffset = new Vector3(rotationIndex*0.5f, 3, 0);
        var changeValue = Mathf.Clamp(toBottle.ChangeValue * 0.25f, 0, 1);

        _ = fromView.transform.DOMove(toView.transform.position + fillOffset, 0.6f);
        await UniTask.Delay(50);
        var l2D = fromView.liquids.Peek();
        l2D.StopAnimation();
        _ = fromView.transform.DORotate(rotationIndex * Vector3.forward * (l2D.Fill - l2D.Precent).GetRotation(), changeValue+0.6f);
        await UniTask.Delay(380);
        _ = fromView.transform.DOMoveY(toView.transform.position.y + 3 - changeValue*3, changeValue);
        await UniTask.Delay(3);
        var lineWater = PoolManager.Get(StrConstants.Prefabs.LiquidPourLinePath) as LiquidPourLine;
        lineWater.transform.SetParent(toView.transform);
        lineWater.startPoint.position = fromView.transform.TransformPoint(fromView.posList[0]);
        await UniTask.Delay(3);
        _ = DOTween.To(() => l2D.Precent, x => l2D.Precent = x, Mathf.Clamp(l2D.Precent - changeValue,0,1), changeValue);
        var top =toView.liquids.Count <=0 ? default(Liquid2DController) : toView.liquids.Peek();
        AudioManager.Instance.PlayWater(changeValue);
        lineWater.endPoint.position = toView.transform.TransformPoint(toView.posList[1]);
        lineWater.SetInfoInit(fromView.transform.TransformPoint(fromView.posList[0] + Vector3.up), l2D.Color.GetColor());

        toView.StartUpdate();
        fromView.StartUpdate();
        if (top!= null && top.Color == l2D.Color)
        {
            _ = DOTween.To(() => top.Precent, x =>
              {
                  lineWater.startPoint.position = fromView.transform.TransformPoint(fromView.posList[0]);
                  top.Precent = x;
                  lineWater.endPoint.position = toView.transform.TransformPoint(toView.posList[1] + (toView.posList[0] - toView.posList[1] - Vector3.up * 3f) * top.Fill);
              }, top.Precent + changeValue, changeValue);
        }
        else
        {
            var l2DNew = PoolManager.Get(toView.transform.GetChild(0), true,StrConstants.Prefabs.WaterPath) as Liquid2DController;

            l2DNew.SetConfigNew(l2D.Color,5- toView.liquids.Count, top == null ? 0 : (int)top.Fill*4);
            await UniTask.Delay(3);
            toView.AddLiquid(l2DNew);
            _ = DOTween.To(() => l2DNew.Precent, x =>
              {
                  lineWater.startPoint.position = fromView.transform.TransformPoint(fromView.posList[0]);
                  l2DNew.Precent = x;
                  lineWater.endPoint.position = toView.transform.TransformPoint(toView.posList[1] + (toView.posList[0] - toView.posList[1] - Vector3.up * 2f) * top.Fill);
              }, changeValue, changeValue);
            top = l2DNew;
        }

        await UniTask.Delay((int)(changeValue * 1000));
        lineWater.Recycle();
        await UniTask.Delay(3);
        fromView.RemoveTopLiquid();
        await UniTask.Delay(3);
        AudioManager.Instance.StopWater();
        top.PlayWaveAnimationOnce();
        await UniTask.Delay(190);
        _ = fromView.transform.DOMove(fromView.BottleModel.originalPos, 0.3f);
        _ = fromView.transform.transform.DORotateQuaternion(Quaternion.identity, 0.3f).SetId(fromView);
        await UniTask.Delay(300);
        fromView.AddSpriteLayerSort(false);
        fromBottle.PouringEnd();
        toBottle.PouringEnd();
        fromView.EndUpdate();
        toView.EndUpdate();
        await UniTask.Delay(3);
        if (gameController.CanRemoveWenHao(fromBottle))
        {
            fromView.HideWenHao();
        }
        gameController.CheckCollectWater();
        PouringNum--;
    }

    private void BackHomeEvent()
    {
        ReferencePool.Instance.Clear<BottleModel>();
        ReferencePool.Instance.Clear<BagModel>();
        gameController.ClearAllCommand();
        UIManager.ShowPanel(nameof(MainPanel));
        foreach (var item in bagViews)
        {
            item.Recycle();
        }
        foreach (var item in bottleViews)
        {
            item.Recycle();
        }
        bagViews.Clear();
        bottleViews.Clear();
        SetBottleNull();
        gameModel.Clear();
        GameLaunch.Instance.isPause = true;
    }

    /// <summary>
    /// ?????????????
    /// </summary>
    /// <param name="colorEnum"></param>
    private void RemoveBottleMaskNum(ColorEnum colorEnum)
    {
        foreach (var item in bottleViews)
        {
            var info = item.BottleModel.OBIMInfo;
            if (info.Id != 0)
            {
                if (info.color == ColorEnum.none || info.color == colorEnum)
                {
                    item.BottleModel.OBIMInfo.num--;
                    item.RemoveMask();
                }
            }
        }
    }

    private void BackPopUpEvent()
    {
        gameController.UndoLastCommand();
    }

    /// <summary>
    /// ?????????
    /// </summary>
    private void AddNewEmptyBottle()
    {
        bool isCreat = false;
        foreach (var item in bottleViews)
        {
            if (item.BottleModel.packageEnum == BottlePackageEnum.InBag)
            {
                if (!isCreat)
                {
                    item.gameObject.SetActive(true);
                    item.BottleModel.Init();
                    item.Initialize(item.BottleModel, OnBottleClicked);
                    item.ShowBottle();
                    isCreat = true;
                }
                else
                {
                    UIManager.GetPanel_Name(nameof(GamePanel)).InvokeMethod(MethodNameStr.ActiveAddPopUp, true);
                    break;
                }
            }
        }
    }

    /// <summary>
    /// ??????????
    /// </summary>
    private void RandomPopUp()
    {
        foreach (var item in bottleViews)
        {
            item.TriggerRandomPop();
        }
    }

    /// <summary>
    /// ?????????????
    /// </summary>
    private void RandomPopUpCompeleted(BottleView bottleView)
    {
        foreach (var item in bottleViews)
        {
            item.TriggerRandomPop(false);
        }
        bottleView.RandomPopCompeleted();
        UIManager.GetPanel_Name(nameof(GamePanel)).InvokeMethod(MethodNameStr.ActiveRandomPopUp,true);
    }

    private void ListRandomSort(BottleView bottleView)
    {
        List<ColorEnum> tempColor = new List<ColorEnum>();
        foreach (var item in bottleView.BottleModel.waters)
        {
            tempColor.Add(item.colorEnum);
        }
        ReorderColors(ref tempColor);
        for (int i = 0; i < bottleView.BottleModel.waters.Count; i++)
        {
            var tempWater = bottleView.BottleModel.waters[i];
            tempWater.colorEnum = tempColor[i];
            bottleView.BottleModel.waters[i] = tempWater;
        }
    }

    void ReorderColors(ref List<ColorEnum> colors)
    {
        if (colors == null || colors.Count == 0)
            return;
        List<ColorEnum> tempColor = new List<ColorEnum>();
        tempColor.Add(colors[0]);
        colors.RemoveAt(0);
        for (int i = 0; i < colors.Count;)
        {
            if (colors[0] == tempColor[0])
            {
                tempColor.Add(colors[0]);
                colors.RemoveAt(0);
            }
            else
            {
                break;
            }
        }
        colors.AddRange(tempColor);
    }
}


public struct OBIMInfo
{
    public int Id;
    public ColorEnum color;
    public int num;
}

public enum BottlePackageEnum
{
    Unpackage,    //δ???
    Packing,     //??????
    Packed,      //??????
    EnteringBag, //??????????
    InBag,       //??????????
}