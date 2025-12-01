using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Liquid2DController : PoolObjBase
{
    public float fill;

    public float Fill
    {
        get
        {
            return fill;
        }
        set
        {
            fill = Mathf.Clamp(value,0,1);
        }
    }
    private float precent;
    public float Precent
    {
        get => precent;
        set
        {
            var sub = value - precent;
            precent = value;
            Fill += sub;
        }
    }
    [SerializeField]
    private SpriteRenderer render;
    private MaterialPropertyBlock propertyBlock;
    [SerializeField]
    private Animation animationSelf;

    public ColorEnum Color { get; private set; }

    private void Awake()
    {
        propertyBlock = new();
    }

    public override void Init(string id)
    {
        base.Init(id);
        Precent = 0;
        Fill = 0;
    }
    /// <summary>
    /// 更新配置
    /// </summary>
    public void SetConfig(ColorEnum colorEnum, int sort, int index)
    {

        Color = colorEnum;
        Fill = 0.25f * (1 + index);
        precent = 0.25f;
        if (render != null)
        {
            render.sortingOrder = sort;
            propertyBlock.SetColor("_Color", colorEnum.GetColor());
            render.SetPropertyBlock(propertyBlock);
        }
        InitTr();
        this.transform.localPosition = new Vector3(-0.04f, -5.62f, 0);
        UpdateView();
    }

    public void ChangeColor(ColorEnum colorEnum)
    {
        Color = colorEnum;
        if (render != null)
        {
            propertyBlock.SetColor("_Color", colorEnum.GetColor());
            render.SetPropertyBlock(propertyBlock);
        }
    }

    public void SetConfigNew(ColorEnum colorEnum, int sort, int index)
    {
        Color = colorEnum;
        Fill = 0.25f * (index);
        precent = 0;
        if (render != null)
        {
            render.sortingOrder = sort;
            propertyBlock.SetColor("_Color", colorEnum.GetColor());
            render.SetPropertyBlock(propertyBlock);
        }
        InitTr();
        this.transform.localPosition = new Vector3(-0.04f, -5.62f, 0);
        UpdateView();
    }

    private void InitTr()
    {
        this.transform.rotation = Quaternion.identity;
        this.transform.localScale = Vector3.one;
    }

    public void SetAddSpriteSort(int n) => render.sortingOrder += n;

    public void SetConfig()
    {
        Fill += 0.25f;
        precent += 0.25f;
        UpdateView();
    }
    private void Update()
    {
        UpdateView();
    }
    public void UpdateView()
    {
        if (render == null) return;
        Vector2 bottom = new Vector2(0.5f, 0.07f);
        Vector2 top = new Vector2(0.5f, 0.83f);

        // 计算中点和总高度
        Vector2 midpoint = (bottom + top) * 0.5f;
        float range = (top - bottom).magnitude;

        // 基础方向（未旋转时垂直向上）
        Vector2 baseDir = (top - bottom).normalized;

        // 当前角度（以度为单位）
        float rotationDeg = -transform.eulerAngles.z;
        float rad = rotationDeg * Mathf.Deg2Rad;
        float s = Mathf.Sin(rad);
        float c = Mathf.Cos(rad);

        // 将方向向量旋转
        Vector2 rotatedDir = new Vector2(baseDir.x * c - baseDir.y * s, baseDir.x * s + baseDir.y * c);

        // fill 映射为 [-0.5, +0.5] 的偏移
        float offset = (Fill - 0.5f) * range;

        // 最终中心点 = 中点 + 偏移 * 旋转方向
        Vector2 ellipseCenter = midpoint + rotatedDir * offset;

        // 传递给 shader
        propertyBlock.SetVector("_EllipseCenter", new Vector4(ellipseCenter.x, ellipseCenter.y, 0, 0));
        propertyBlock.SetFloat("_Rotation", rotationDeg);

        render.SetPropertyBlock(propertyBlock);
    }

    public void IsTop(bool top)
    {
        propertyBlock.SetFloat("_ShowEllipse", top ? 1 : 0);
        render.SetPropertyBlock(propertyBlock);
    }

    public void PlayWaveAnimationOnce()
    {
        AnimationManager.Instance.ActiveAnimation(animationSelf, AnimationNameStr.WaterPunch);
    }

    public void StopAnimation()
    {
        AnimationManager.Instance.StopAnimation(animationSelf);
    }
}
