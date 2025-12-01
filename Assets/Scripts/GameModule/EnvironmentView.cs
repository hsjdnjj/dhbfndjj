using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using DG.Tweening;

public class EnvironmentView : MonoBehaviour
{
    public Transform commonTr { get; private set; }
    public Transform challengeTr { get; private set; }
    private Vector3 commonPos = new Vector3(60,0,0);
    private Vector3 challengePos = new Vector3(-60,0,0);
    private void Awake()
    {
        commonTr = this.transform.GetChild(0);
        challengeTr = this.transform.GetChild(1);
    }
    public void Init()
    {
        commonTr.gameObject.SetActive(false);
        challengeTr.gameObject.SetActive(false);
    }
    public void ShowCommonVis()
    {
        ShowVis(commonTr);
    }

    public void SetCommonPos()
    {
        if (!commonTr.gameObject.activeInHierarchy)
        {
            commonTr.gameObject.SetActive(true);
        }
        commonTr.localPosition = commonPos;
    }


    public async void ShowChallengeVis()
    {
        challengeTr.localPosition = challengePos;
        await UniTask.Delay(50);
        ShowVis(challengeTr);
    }

    private void ShowVis(Transform tr)
    {
        tr.DOLocalMoveX(0, 0.5f).SetEase(Ease.OutBack);
    }
}
