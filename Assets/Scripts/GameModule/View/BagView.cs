using DG.Tweening;
using UnityEngine;

public class BagView : PoolObjBase
{
    public ColorEnum colorEnum;
    public SpriteRenderer advIcon;
    public SpriteRenderer bagSprite;
    private Sprite spriteOriginal;
    public BagModel bagModel;
    public event System.Action<BagView> OnBagClicked;
    [SerializeField]
    private Animation animationSelf;

    public void Init(BagModel tempBag)
    {
        OnBagClicked = null;
        bagModel = tempBag;
        advIcon.gameObject.SetActive(true);
        bagSprite.transform.localPosition = Vector3.zero;
        bagSprite.sortingLayerID = 0;
        UpdateView();
    }

    /// <summary>
    /// �����������
    /// </summary>
    public void UpdateView()
    {
        spriteOriginal = bagSprite.sprite =
                       AssetsManager.Instance.LoadAssetImmediate<Sprite>($"{StrConstants.Prefabs.CommonGameSpritePath}{bagModel.color}{Suffix.Prefab}");
        UpdataAdvIcon();
    }

    /// <summary>
    /// ���Ŵ������
    /// </summary>
    private void ActivePackageAnim()
    {
        //չʾ���ڴ���
        bagSprite.sprite = AssetsManager.Instance.LoadAssetImmediate<Sprite>
                ($"{StrConstants.Prefabs.CommonGameSpritePath}{bagModel.color}2{Suffix.Sprite}");
        SetLayer(15);
        AnimationManager.Instance.ActiveAnimation(animationSelf, AnimationNameStr.UpAnim);
        AudioManager.Instance.PlaySFX(StrConstants.AudioClipPath.Fly);
    }

    public void SetOriganalSprite() => bagSprite.sprite = spriteOriginal;

    public void ResetModle()
    {
        bagModel.Reset(StateChange);
        bagModel.SetStateChange(BagStateEnum.Unlocked);
        EventManager.Instance.TriggerEvent(EventNameStr.CreatBag);
        SetLayer(0);
    }

    private void ShowBag()
    {
        AnimationManager.Instance.ActiveAnimation(animationSelf, AnimationNameStr.DownAnim);
    }

    public void SetModelAvailable() => bagModel.SetStateChange(BagStateEnum.Available);

    private void SetLayer(int tempLayer) => bagSprite.sortingOrder = tempLayer;

    private void UpdataAdvIcon() => advIcon.gameObject.SetActive(bagModel.bagStateEnum == BagStateEnum.Locked);

    private void OnMouseDown()
    {
        if (bagModel.bagStateEnum == BagStateEnum.Locked)
        {
            this.transform.DOPunchScale(Vector3.one*0.1f,0.3f);
            AdvManager.ShowReward((item)=> {
                if (item)
                {
                    OnBagClicked?.Invoke(this);
                }
            });
        }
    }

    public void StateChange(BagStateEnum bagState)
    {
        switch (bagState)
        {
            case BagStateEnum.Locked:
                UpdataAdvIcon();
                break;
            case BagStateEnum.Unlocked:
                UpdataAdvIcon();
                break;
            case BagStateEnum.IsSet:
                UpdateView();
                break;
            case BagStateEnum.Showing:
                ShowBag();
                break;
            case BagStateEnum.Available:
                EventManager.Instance.TriggerEvent(EventNameStr.CheckCollectWater);
                break;
            case BagStateEnum.Packing:
                ActivePackageAnim();
                break;
            case BagStateEnum.Packed:
                break;
            default:
                break;
        }
    }
}
