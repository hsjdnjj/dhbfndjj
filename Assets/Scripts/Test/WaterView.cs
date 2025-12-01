using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class WaterView : MonoBehaviour
{
    public Transform ellipse;
    public Transform bodyRoot;
    public List<SpriteRenderer> ellipseSR;
    public List<SpriteRenderer> bodySR;
    int currentWaterCount;
    public float speedModifier=1f;
    
    public void Init(ColorEnum color,bool isFull=true,bool isTop=false)
    {
        SetWaterColor(color);
        if (isFull) SetOnFullState();
        else SetOnStartState();
        if(isTop) ShowEllipse();
        else HideEllipse();
    }
    public void SetWaterColor(ColorEnum color)
    {
        Color getColor = CommonTool.GetColor(color);
        foreach (var sr in ellipseSR)
        {
            sr.color = getColor;
        }
        foreach (var sr in bodySR)
        {
            sr.color = getColor;
        }
    }
    

    public void HideEllipse()
    {
        ellipse.gameObject.SetActive(false);
        ellipse.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void ShowEllipse()
    {
        ellipse.gameObject.SetActive(true);
        ellipse.GetComponent<SpriteRenderer>().enabled = true;
    }

    public void SetOnStartState()
    {
        ellipse.localPosition = new Vector3(0, -1f, 0);
        bodyRoot.localPosition = new Vector3(0, -1f, 0);
    }

    public void SetOnFullState()
    {
        ellipse.localPosition = Vector3.zero;
        bodyRoot.localPosition = Vector3.zero;
    }

    public async UniTask StartWaterUp(float completeTime)
    {
        float currentY = ellipse.localPosition.y;
        float startTime = Time.time;
        while (currentY<0)
        {
            currentY+=Time.fixedDeltaTime*speedModifier*(1/completeTime);
            currentY = Mathf.Clamp(currentY, -1f, 0);
            ellipse.localPosition=new Vector3(0,currentY,0);
            bodyRoot.localPosition=new Vector3(0,currentY,0);
            await UniTask.WaitForFixedUpdate(CancellationToken.None);
        }
    }
}
