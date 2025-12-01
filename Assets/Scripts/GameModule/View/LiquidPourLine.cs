using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LiquidPourLine : PoolObjBase,IUpdatable
{
    [Header("References")]
    public Transform startPoint;   // 起点（瓶口）
    public Transform centerPoint;  // 弧线控制点（可自由拖动）
    public Transform endPoint;     // 终点（地面）

    [Header("Curve Settings")]
    [Range(0, 1)] public float progress = 1f;          // 正向进度（start → end）
    [Range(0, 1)] public float reverseProgress = 0f;   // 反向进度（end → start）
    public int segmentCount = 10;                      // 曲线分段
    public float widthTop = 0.16f;                     // 顶部线宽
    public float widthBottom = 0.6f;                  // 底部线宽
    
    float endPointProgress;
    private LineRenderer line;
    private LineRenderer Line
    {
        get
        {
            if (line == null)
            {
                line = GetComponent<LineRenderer>();
            }
            return line;
        }
    }
    private Vector3[] positions;

    private ParticleSystem ps;
    private ParticleSystem PS
    {
        get
        {
            if (ps == null)
            {
                ps = endPoint.GetComponentInChildren<ParticleSystem>();
            }
            return ps;
        }
    }

    public override void Appear()
    {
        PS.gameObject.SetActive(false);
        base.Appear();
        Line.positionCount = 0;
    }
    public void SetInfoInit(Vector3 center, Color color)
    {
        //Line.positionCount = segmentCount;
        progress = 0;
        DOTween.To(() => progress, x => progress = x, 1, 0.1f).OnComplete(()=> {
            PS.gameObject.SetActive(true);
            PS.Play();
        });
        centerPoint.transform.position = center;
        Line.startColor = color;
        Line.endColor = color;
        reverseProgress = 0;
        var mian = PS.main;
        mian.startColor = color;
        positions = new Vector3[segmentCount];
        UpdateManager.Instance.Register(this);
    }

    public void OnUpdate()
    {
        if (!startPoint || !centerPoint || !endPoint || !Line)
            return;
        Vector3 p0 = startPoint.position;
        Debug.Log(progress);
        Vector3 p2 = centerPoint.position+(endPoint.position - centerPoint.position) * progress;
        //p2.y*=endPoint.position.y;
        p2.x=endPoint.position.x;
        Vector3 p1 = centerPoint.position = new Vector3(p2.x,p0.y-0.2f,0);

        // 计算有效长度（正向或反向）
        float totalVisible = Mathf.Clamp01(progress - reverseProgress);
        if (totalVisible <= 0.001f)
        {
            Line.positionCount = 0;
            return;
        }

        positions[0] = p0;
        positions[1] = p1;
        positions[2] = p2;
        //positions[2] = GetQuadraticBezierPoint(p0, p1, p2, progress);

        // 更新 LineRenderer
        Line.positionCount = segmentCount;
        Line.SetPositions(positions);
        Line.startWidth = widthTop;
        Line.endWidth = widthBottom;
    }

    private Vector3 GetQuadraticBezierPoint(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        float u = 1 - t;
        return (u * u * p0) + (2 * u * t * p1) + (t * t * p2);
    }

    public override void Recycle()
    {
        base.Recycle();
        UpdateManager.Instance.Unregister(this);
    }
}
