
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using Rubik_Tools.UIFrame;
using Rubik_Tools;
using System.Collections.Generic;

public class ChallengePanel : ChallengePanelComponents
{

    private Animation animationUI;
    private Animation AnimationUI
    {
        get
        {
            if (animationUI == null)
            {

                animationUI = RecttransformBg.GetComponent<Animation>();
            }
            return animationUI;
        }
    }
    [SerializeField]
    private List<Sprite> dayUIS;
    [SerializeField]
    private List<DayUI> dayList;

    private int currentDayIndex;
    private DayUI curretClickDayUI;

    public override void Init()
    {
        base.Init();
        DataManager.Instance.DailyChallengeCtrl.DailyChallengeInfo.recordDay.StartListening((item) =>
        {
            ImageBar2.fillAmount = Mathf.Clamp(item / 10,0,1);
        });
        DataManager.Instance.DailyChallengeCtrl.DailyChallengeInfo.getReward1.StartListening((item) =>
        {
            ButtonextendPackage1.enabled = item;
        });
        DataManager.Instance.DailyChallengeCtrl.DailyChallengeInfo.getReward2.StartListening((item) =>
        {
            ButtonextendPackage2.enabled = item;
        });
        DataManager.Instance.DailyChallengeCtrl.DailyChallengeInfo.getReward3.StartListening((item) =>
        {
            ButtonextendPackage3.enabled = item;
        });
        InitUI();
    }

    public override void Open(params object[] args)
    {
        base.Open(args);
        AnimationManager.Instance.ActiveAnimation(AnimationUI,AnimationNameStr.UIOPen);
        OnclickDayUI(dayList[currentDayIndex]);
    }

    public override void InvokeMethod(string methodName, params object[] args)
    {
        base.InvokeMethod(methodName, args);
        if (methodName == nameof(OnclickDayUI))
        {
            OnclickDayUI(args[0] as DayUI);
        }
    }

    private void InitUI()
    {

        var fristDay = DataManager.Instance.DailyChallengeCtrl.DailyChallengeInfo.challengeRecords[0];
        int weekIndex = fristDay.weekDay - 1;
        if (weekIndex < 0) weekIndex = 7;
        currentDayIndex = DataManager.Instance.DailyChallengeCtrl.IndexCurrent-1 + weekIndex;
        int indexDayUI = 0;
        for (int i = 0; i < weekIndex; i++)
        {
            dayList[i].transform.localScale = Vector3.zero;
            indexDayUI++;
        }
        foreach (var item in DataManager.Instance.DailyChallengeCtrl.DailyChallengeInfo.challengeRecords)
        {
            if (indexDayUI < currentDayIndex)
            {
                dayList[indexDayUI].Init(dayUIS[0],indexDayUI,true,item.day);
            }
            else  if(indexDayUI == currentDayIndex)
            {
                dayList[indexDayUI].Init(dayUIS[1], indexDayUI, true, item.day);
                curretClickDayUI = dayList[indexDayUI];
            }
            else
            {
                dayList[indexDayUI].Init(dayUIS[2], indexDayUI, false, item.day);
            }
            indexDayUI++;
            if (indexDayUI >= dayList.Count-1)
            {
                break;
            }
        }
        for (int i = indexDayUI; i < dayList.Count; i++)
        {
            dayList[i].transform.localScale = Vector3.zero;
            indexDayUI++;
        }
    }

    public void OnclickDayUI(DayUI dayUI)
    {
        curretClickDayUI.UpdateUI(dayUIS[0]);
        dayList[dayUI.index].UpdateUI(dayUIS[1]);
        ButtonextendAdsBtn.gameObject.SetActive(dayUI.index != currentDayIndex);
        ButtonextendStartBtn.gameObject.SetActive(dayUI.index == currentDayIndex);
        curretClickDayUI = dayUI;
    }

    protected override void OnButtonextendPackage1Clicked()
    {

    }

    protected override void OnButtonextendPackage2Clicked()
    {

    }

    protected override void OnButtonextendPackage3Clicked()
    {

    }

    protected override void OnButtonextendStartBtnClicked()
    {
        EventManager.Instance.TriggerEvent(EventNameStr.GameStartChallenge);
    }

    protected override void OnButtonextendAdsBtnClicked()
    {

    }

    protected override void OnButtonextendCloseBtnClicked()
    {
           this.Close();
    }
}
