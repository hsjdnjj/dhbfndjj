
using UnityEngine;
using Rubik_Tools;
public class GamePanel : GamePanelComponents
{
    private bool isPouring;

    private void Start()
    {
        EventManager.Instance.AddEvent(EventNameStr.BackPopEnable,BackPopEnable);
        EventManager.Instance.AddEvent(EventNameStr.BackPopUnenable,BackPopUnenable);
    }
    public override void Init()
    {
        base.Init();
        DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.gameLevel.StartListening((ite
            ) => TextmeshprouguiLevelTex.text = $"Level {ite}");

        DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.coin.StartListening((ite
    ) => TextmeshprouguiCoinText.text = ite.ToString());
        
        DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.backItemCount.StartListening((ite) =>
        {
            if (ite == 0)
            {
                TextCount.gameObject.SetActive(false);
                ImageAdvIcon.gameObject.SetActive(true);
            }
            else
            {
                TextCount.text = ite.ToString();
                TextCount.gameObject.SetActive(true);
                ImageAdvIcon.gameObject.SetActive(false);
            }
        });
        
        DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.reSortItemCount.StartListening((ite) =>
        {
            if (ite == 0)
            {
                TextCount1.gameObject.SetActive(false);
                ImageAdvIcon1.gameObject.SetActive(true);
            }
            else
            {
                TextCount1.text = ite.ToString();
                TextCount1.gameObject.SetActive(true);
                ImageAdvIcon1.gameObject.SetActive(false);
            }
        });
        
        DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.addBottleItemCount.StartListening((ite) =>
        {
            if (ite == 0)
            {
                TextCount2.gameObject.SetActive(false);
                ImageAdvIcon2.gameObject.SetActive(true);
            }
            else
            {
                TextCount2.text = ite.ToString();
                TextCount2.gameObject.SetActive(true);
                ImageAdvIcon.gameObject.SetActive(false);
            }
        });
    }

    public override void InvokeMethod(string methodName, params object[] args)
    {
        base.InvokeMethod(methodName, args);

        switch (methodName)
        {
            case nameof(ChangeInterctable):
                ChangeInterctable((int)args[0] > 0);
                break;
            case nameof(ActiveAddPopUp):
                ActiveAddPopUp((bool)args[0]);
                break;
            case nameof(ActiveRandomPopUp):
                ActiveRandomPopUp((bool)args[0]);
                break;
            default:
                break;
        }
    }

    private void ChangeInterctable(bool isActive)
    {
        ButtonextendBackBtn.interactable = isActive;
    }

    private void ActiveAddPopUp(bool isActive) => ButtonextendAddBtn.interactable = isActive;
    private void ActiveRandomPopUp(bool isActive) => ButtonextendRandomBtn.interactable = isActive;
    protected override void OnButtonextendSetBtnClicked()
    {
        UIManager.ShowPanel(nameof(SetPanel),1);
    }

    protected override void OnButtonextendBackBtnClicked()
    {
        ChangeInterctable(false);

        if (!isPouring)
        {
            if (DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.backItemCount.Value > 0)
            {
                Debug.Log("使用道具成功");
                DataManager.Instance.PlayerResourceDataCtrl.ChangeItemCount(-1, ItemType.Back);
                EventManager.Instance.TriggerEvent(EventNameStr.BackPopUpEvent);
            }
            else
            {
                AdvManager.ShowReward((item) => {
                    if (item)
                    {
                        Debug.Log("看广告获取成功");
                        EventManager.Instance.TriggerEvent(EventNameStr.BackPopUpEvent);
                    }
                    else
                    {
                        ChangeInterctable(true);
                    }
                });
            }
        }
        else
        {
            PoolManager.Get(ImageBG.transform,true,StrConstants.Prefabs.TipPath);
            ChangeInterctable(true);

        }
    }

    protected override void OnButtonextendRandomBtnClicked()
    {
        ButtonextendRandomBtn.interactable = false;
        if (!isPouring)
        {
            if (DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.reSortItemCount.Value > 0)
            {
                Debug.Log("使用道具成功");
                DataManager.Instance.PlayerResourceDataCtrl.ChangeItemCount(-1, ItemType.Resort);
                EventManager.Instance.TriggerEvent(EventNameStr.RandomPopUp);
            }
            else
            {
                AdvManager.ShowReward((item) => {
                    if (item)
                    {
                        Debug.Log("看广告获取成功");
                        EventManager.Instance.TriggerEvent(EventNameStr.RandomPopUp);
                    }
                    else
                    {
                        ButtonextendRandomBtn.interactable = true;
                    }
                });
            }
        }
        else
        {
            PoolManager.Get(ImageBG.transform, Vector3.zero, StrConstants.Prefabs.TipPath);
            ButtonextendRandomBtn.interactable = true;
        }
    }

    protected override void OnButtonextendAddBtnClicked()
    {
        ActiveAddPopUp(false);
        if (DataManager.Instance.PlayerResourceDataCtrl.PlayerResourceData.addBottleItemCount.Value > 0)
        {
            Debug.Log("使用道具成功");
            DataManager.Instance.PlayerResourceDataCtrl.ChangeItemCount(-1,ItemType.AddBottle);
            EventManager.Instance.TriggerEvent(EventNameStr.AddNewEmptyBottle);
        }
        else
        {
            AdvManager.ShowReward((item) => {
                if (item)
                {
                    Debug.Log("看广告获取成功");
                    EventManager.Instance.TriggerEvent(EventNameStr.AddNewEmptyBottle);
                }
                else
                {
                    ActiveAddPopUp(true);
                }
            });
        }
    }

    private void BackPopEnable()
    {
        isPouring = false;
    }

    private void BackPopUnenable()
    {
        isPouring = true;
    }
}
