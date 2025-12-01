using Rubik_Tools;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayUI : MonoBehaviour
{
    [SerializeField]
    private Image spriteImg;

    /// <summary>
    /// 在日历list的索引
    /// </summary>
    public int index { get; private set; }
    public int day { get; private set; }
    [SerializeField]
    private Button btn;
    [SerializeField]
    private TextMeshProUGUI dayText;

    public void Init(Sprite sprite,int indextemp,bool canClick,int day)
    {

        spriteImg.sprite = sprite;
        index = indextemp;
        btn.onClick.AddListener(OnClick);
        dayText.text = day.ToString();
        btn.enabled = canClick;
    }

    public void UpdateUI(Sprite sprite)
    {
        spriteImg.sprite = sprite;
    }

    private void OnClick()
    {
        UIManager.GetPanel_Name(nameof(ChallengePanel)).InvokeMethod(MethodNameStr.OnclickDayUI, this);
    }
}
