
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using Rubik_Tools.UIFrame;
using Rubik_Tools;
using DG.Tweening;
public class VictoryPanel : VictoryPanelComponents,IUpdatable
{
	private int[] barArray = new int[] { -207,-74,66,200};
	private Animation animationUI;
    private RectTransform barIconRect;
	private Animation Animation
    {
        get
        {
            if (animationUI == null)
            {
                animationUI = ImageBG.transform.GetComponent<Animation>();
            }
			return animationUI;
        }
    }

    private Tween barTween;
    private int coinValue;
    private int coinValueMutile;
    public override void Init()
    {
        base.Init();
        barIconRect = ImageBarIcon.rectTransform;
        barTween = barIconRect.DOAnchorPosX(290,1).SetEase(Ease.Linear).SetLoops(-1,LoopType.Yoyo).SetAutoKill(false);
        barTween.Pause();
    }

    public override void Open(params object[] args)
    {
        coinValue = args.Length > 0 ? (int)args[0] : 20;
        if (!IsShowing)
        {
            AnimationManager.Instance.ActiveAnimation(Animation, AnimationNameStr.VicOpen);
            barTween.Play();
            UpdateManager.Instance.Register(this);
        }
        base.Open(args);
    }
    public override void Close()
    {
        base.Close();
        UpdateManager.Instance.Unregister(this);
        if (barTween.IsPlaying())
        {
            barTween.Pause();
        }
    }
    protected override void OnButtonextendAdsBtnClicked()
	{
        AdvManager.ShowReward((item)=> {
            if (!item) return;
            UpdateManager.Instance.Unregister(this);
            AddCoin(coinValueMutile);
            barTween.Pause();
            EventManager.Instance.TriggerEvent(EventNameStr.GameStart);
            Close();
        });
    }

	protected override void OnButtonextendNextBtnClicked()
	{
        AddCoin(coinValue);
        Close();
        EventManager.Instance.TriggerEvent(EventNameStr.GameStart);
    }

    private void AddCoin(int numTemp)
    {
        DataManager.Instance.PlayerResourceDataCtrl.ChangeCoin(numTemp);
    }

    public void OnUpdate()
    {
        coinValueMutile = coinValue;
        var tempX = barIconRect.anchoredPosition.x;
        if (tempX  < barArray[0] || tempX> barArray[3])
        {
            coinValueMutile *= 2;
        }else if (tempX < barArray[1] || tempX > barArray[2])
        {
            coinValueMutile *= 3;
        }else if (tempX > barArray[1] && tempX < barArray[2])
        {
            coinValueMutile *= 5;
        }
        TextmeshprouguiAdsValue.text = coinValueMutile.ToString();
    }
}
