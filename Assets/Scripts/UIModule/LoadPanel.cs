
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using Rubik_Tools.UIFrame;
using Rubik_Tools;

public class LoadPanel : LoadPanelComponents,IUpdatable
{

    private float loadTime = 0;
    public override void Init()
    {
        base.Init();
        SetBarInfo(0);
        UpdateManager.Instance.Register(this);
    }

    private void SetBarInfo(float tempValue)
    {
        ImagePregressBarFill.fillAmount = tempValue;
        TextmeshprouguiBarText.text = $"{(tempValue * 100).ToString("F1")}%";
    }

    public void OnUpdate()
    {
        if (loadTime < 1)
        {
            SetBarInfo(loadTime += Time.deltaTime);
        }
        else
        {
            if (TimeManager.Instance.IsNetworkConnected)
            {
                UIManager.ShowPanel(nameof(MainPanel));
                loadTime = 1;
                SetBarInfo(loadTime);
                UpdateManager.Instance.Unregister(this);
                Close();
            }
            else
            {
                SetBarInfo(0.99f);
            }
        }
    }
}
