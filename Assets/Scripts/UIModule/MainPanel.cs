
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using Rubik_Tools.UIFrame;
using Rubik_Tools;
public class MainPanel : MainPanelComponents
{
    public override void Init()
    {
        base.Init();
		DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.coin.StartListening(
			(item) =>
			{
				TextmeshprouguiCoinText.text = item.ToString();
			}
			);
    }

    public override void Open(params object[] args)
    {
        base.Open(args);
		UIManager.HidePanel(nameof(GamePanel));
		TextmeshprouguiStartBtnText.text = $"Level {DataManager.Instance.PlayerResourceDataCtrl.level}";
    }

    protected override void OnButtonextendSetBtnClicked()
	{
		UIManager.ShowPanel(nameof(SetPanel),0);
	}

	protected override void OnButtonextendStartBtnClicked()
	{
		EventManager.Instance.TriggerEvent(EventNameStr.GameStart);
	}

	protected override void OnButtonextendChallengeBtnClicked()
	{
		UIManager.ShowPanel(nameof(ChallengePanel));
	}
}
