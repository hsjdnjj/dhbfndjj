using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using System;
using Cysharp.Threading.Tasks;
using Spine.Unity;

public class BottleView : PoolObjBase,IUpdatable
{
    public BottleModel BottleModel { get; private set; }
    private Stack<Liquid2DController> _liquids = new();
    public Stack<Liquid2DController> liquids
    {
        get { return _liquids; }
        private  set
        {
            _liquids = value;
        }
    }
    private bool isSelected = false;
    /// <summary>
    /// �Ƿ�����ʹ���������
    /// </summary>
    public bool usingRandomPopUp { get; private set; }

    public int BottleIndex => BottleModel.index;
    public event Action<BottleView> OnBottleClicked;
    private Animator animator;
    private Animator AnimatorSelf
    {
        get
        {
            if (animator == null)
            {
                animator = this.transform.GetComponent<Animator>();
            }
            return animator;
        }
    }

    public List<Vector3> posList = new List<Vector3>();
    public Transform maskContianer;
    public TextMeshPro numText;
    public ParticleSystem randomParticle;
    public SpriteRenderer bottleSprite;
    private Sequence pourTween;
    [SerializeField]
    private SkeletonAnimation skeletonAnimation;
    [SerializeField]
    private List<SpriteRenderer> wenHaoList = new List<SpriteRenderer>();

    public void Initialize(BottleModel model, Action<BottleView> bottleClickedTemp)
    {
        OnBottleClicked = null;
        usingRandomPopUp = false;
        randomParticle.gameObject.SetActive(false);
        foreach (var item in liquids)
        {
            item.Recycle();
        }
        liquids.Clear();
        this.BottleModel = model;
        OnBottleClicked += bottleClickedTemp;
        this.transform.localScale = Vector3.one;
        for (int i = 0; i < 4; i++)
        {
            if (BottleModel.waters.Count>i)
            {
                wenHaoList[i].gameObject.SetActive(BottleModel.waters[i].isMask);
            }
            else
            {
                wenHaoList[i].gameObject.SetActive(false);
            }
            wenHaoList[i].color = Color.white;

        }
        AnimationManager.Instance.ActiveAnimator(AnimatorSelf, CommonTool.IdleBottlesHash);
        SetAlpha();
        UpdateView();
        UpdateMask();
    }

    
    public void HideWenHao()
    {
        wenHaoList[BottleModel.waters.Count - 1].DOFade(0, 0.3f);
        var tempList = BottleModel.waters;
        if (tempList.Count>1 && tempList[^1].colorEnum == tempList[^2].colorEnum && !tempList[^2].isMask )
        {
            _liquids.Pop().Recycle();
            _liquids.Peek().SetConfig();
        }
        else
        {
            _liquids.Peek().ChangeColor(tempList[^1].colorEnum);
        }

        tempList[tempList.Count - 1] = new WaterStruct(_liquids.Peek().Color, false);
        UpdateSprites();
    }
    
    private void UpdateView()
    {
        int n = 0;
        Liquid2DController liquid = default;
        foreach (var item in BottleModel.waters)
        {
            if (liquid != default && liquid.Color == item.colorEnum && !item.isMask)
            {
                liquid.SetConfig();
            }
            else
            {
                liquid = PoolManager.Get(this.transform.GetChild(0), true, StrConstants.Prefabs.WaterPath) as Liquid2DController;
                liquid.SetConfig(item.GetColorEnum(), 5 - liquids.Count, n);
                AddLiquid(liquid);
            }
            n++;
        }
        UpdateSprites();
    }

    public void UnlockedAnimation()
    {
        maskContianer.GetChild(1).gameObject.SetActive(false);
        this.transform.DOPunchScale(Vector3.one*0.1f,0.35f);
    }
    public void RemoveMask()
    {
        SetlockedNum();
        if (BottleModel.OBIMInfo.num <= 0)
        {
            BottleModel.OBIMInfo.Id = 0;
            skeletonAnimation.AnimationState.SetAnimation(0, "animation", false);
        }
    }
    private void SetAlpha()
    {
        skeletonAnimation.AnimationState.SetEmptyAnimation(0, 0f); // ���ÿն���
        skeletonAnimation.Skeleton.SetToSetupPose(); // ���ù�����������[citation:3]
    }


    private void UpdateMask()
    {
        if (BottleModel.OBIMInfo.Id == 0)
        {
            maskContianer.GetChild(0).gameObject.SetActive(false);
            maskContianer.GetChild(1).gameObject.SetActive(false);
            return;
        }
        if (BottleModel.OBIMInfo.Id != 100)
        {
            maskContianer.GetChild(0).gameObject.SetActive(true);
            maskContianer.GetChild(1).gameObject.SetActive(false);
            skeletonAnimation.Skeleton.SetColor(BottleModel.OBIMInfo.color.GetColor());
            SetlockedNum();
        }
        else
        {
            maskContianer.GetChild(0).gameObject.SetActive(false);
            maskContianer.GetChild(1).gameObject.SetActive(true);
        }
    }
    public void UpdateSprites()
    {
        if (liquids.Count == 0)
        {
            return;
        }
        foreach (var item in liquids)
        {
            item.IsTop(false);
        }
        liquids.Peek().IsTop(true);
    }

    private void SetlockedNum()
    {
        if (BottleModel.OBIMInfo.Id == 4)
        {
            if (BottleModel.OBIMInfo.num < 1)
            {
                numText.gameObject.SetActive(false);
            }
            else
            {
                numText.text = BottleModel.OBIMInfo.num.ToString();
            }
        }
    }

    public void RemoveTopLiquid()
    {
        var l2d = liquids.Peek();
        if (l2d.Precent>0.15f)
        {
            return;
        }
        liquids.Pop();
        l2d.Recycle();
        Invoke(nameof(UpdateSprites),Time.deltaTime*2);
    }

    public void AddLiquid(Liquid2DController liquid2D)
    {
        liquids.Push(liquid2D);
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        SetSelctAnim(selected);
    }

    private void SetSelctAnim(bool selected)
    {
        AnimationManager.Instance.ActiveAnimator(AnimatorSelf, selected? CommonTool.SelectUpHash: CommonTool.SelecDownHash);
        if (liquids.Count > 0)
        {
            liquids.Peek().PlayWaveAnimationOnce();
        }
    }

    /// <summary>
    /// ��ˮʱ�㼶���󣬵���ָ�
    /// </summary>
    /// <param name="add"></param>
    public void AddSpriteLayerSort(bool add)
    {
        var n = add ? 12 : -12;
        bottleSprite.sortingOrder += n;
        foreach (var item in liquids)
        {
            item.SetAddSpriteSort(n);
        }
        foreach (var item in wenHaoList)
        {
            item.sortingOrder += n;
        }
    }

    public void PourWaterAnimation()
    {
        foreach (var item in liquids)
        {
            item.UpdateView();
        }
    }

    public void JumpToBag(Vector3 endPos)
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(this.transform.DOJump(endPos, 15, 1, 0.5f));
        sequence.Join(this.transform.DOScale(Vector3.one*0.5f,0.5f));
        sequence.OnComplete(()=> 
        {
            this.gameObject.SetActive(false);
            BottleModel.SetPackageState(BottlePackageEnum.InBag);
        }
        );
    }

    public async void ShowCompeletedAniamtion()
    {
        AudioManager.Instance.PlaySFX(StrConstants.AudioClipPath.BagCompeleted);
        ShowEffect_cha();
        await UniTask.Delay(600);
        AnimationManager.Instance.ActiveAnimator(AnimatorSelf, CommonTool.SealingBottlesHash);
    }

    private void ShowEffect_cha()
    {
        var effect = PoolManager.Get(this.transform, true, StrConstants.Prefabs.CompeletedContainerPath) as CompeletedContainer;
        effect.Set(BottleModel.TopColor.GetColor());
    }

    private void OnMouseDown()
    {
        if (GameLaunch.Instance.isPause) return;
        if (BottleModel.IsCompeleted) return;
        if (BottleModel.isPouring) return;
        OnBottleClicked?.Invoke(this);
    }

    public void OnUpdate()
    {
        PourWaterAnimation();
    }
    public void StartUpdate()
    {
        UpdateManager.Instance.Register(this);
    }

    public void EndUpdate()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public override void Recycle()
    {
        base.Recycle();
        OnBottleClicked = null;
        foreach (var item in _liquids)
        {
            item.Recycle();
        }
        _liquids.Clear();
    }

    public void ShowBottle()
    {
        this.transform.localScale = Vector3.one;
        this.transform.position = BottleModel.originalPos;
        ShowEffect_cha();
    }

    public void TriggerRandomPop(bool isStartRandom = true)
    {
        usingRandomPopUp = isStartRandom;
        if (BottleModel.GetColorNum()>1)
        {
            randomParticle.gameObject.SetActive(isStartRandom);
            if (isStartRandom)
            {
                randomParticle.Play();
            }
        }
    }

    public void RandomPopCompeleted()
    {
        foreach (var item in liquids)
        {
            item.Recycle();
        }
        liquids.Clear();
        UpdateView();
    }

    public void ShowRandomEffect()
    {
        foreach (var item in liquids)
        {
            item.Recycle();
        }
        liquids.Clear();
        UpdateView();
    }
    
    //回退
    public void BackPopUp(ColorEnum colorEnum)
    {
        var tempValue = (float)BottleModel.ChangeValue / BottleModel.capacity;
        if (tempValue > 0)
        {
            var top = liquids.Count <= 0 ? default(Liquid2DController) : liquids.Peek();
            if (top != null && top.Color == colorEnum)
            {
                top.Precent += tempValue;
            }
            else
            {
                var l2DNew = PoolManager.Get(transform.GetChild(0), true, StrConstants.Prefabs.WaterPath) as Liquid2DController;
                l2DNew.SetConfigNew(colorEnum, 5 - liquids.Count, liquids.Count>0?(int)(liquids.Peek().Fill * 4): 0);
                l2DNew.Precent = tempValue;
                AddLiquid(l2DNew);
            }
        }
        else
        {
            var l2D = liquids.Peek();
            l2D.Precent += tempValue;
            if (l2D.Precent <0.15f)
            {
                RemoveTopLiquid();
            }
            else
            {
                l2D.UpdateView();
                l2D.PlayWaveAnimationOnce();
            }
        }
        Invoke(nameof(UpdateSprites),Time.deltaTime*2);
    }
}
