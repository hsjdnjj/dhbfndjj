using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TestBottle : MonoBehaviour
{
    [SerializeField] List<WaterView> waterView;
    public int waterCount;
    WaterView topView;
    int topViewIndex;
    
    void Start()
    {
        Init();
    }

    public void Init()
    {
        foreach (var view in waterView)
        {
            view.SetWaterColor(ColorEnum.red);
            view.gameObject.SetActive(true);
            view.HideEllipse();
        }
        //显示顶部Ellipse；
        if (waterCount > 0)
        {
            topView = waterView[waterCount - 1];
            waterView[waterCount-1].ShowEllipse();
            topViewIndex = waterCount - 1;
        }
        for (int i = waterCount; i < waterView.Count; i++)
        {
            waterView[i].gameObject.SetActive(false);
        }
    }

    void HideAllWater()
    {
        foreach (var view in waterView)
        {
            view.gameObject.SetActive(false);
        }
    }

    void Anim_FirstWaterComplete()
    {
        waterView[3].HideEllipse();
        waterView[2].ShowEllipse();
        waterView[3].gameObject.SetActive(false);
    }

    void Anim_SecondWaterComplete()
    {
        waterView[2].HideEllipse();
        waterView[1].ShowEllipse();
        waterView[2].gameObject.SetActive(false);
    }

    void Anim_ThirdWaterComplete()
    {
        waterView[1].HideEllipse();
        waterView[0].ShowEllipse();
        waterView[1].gameObject.SetActive(false);
    }

    void Anim_AllWaterComplete()
    {
        waterView[0].HideEllipse();
        waterView[0].gameObject.SetActive(false);
    }

    public async void AddWater(int count,float oneWaterTime)
    {
        while (count>0)
        {
            if (topView != null)
            {
                //已经充满了
                if (topViewIndex == 3)
                {
                    Debug.Log("已充满,重置");
                    HideAllWater();
                    topView = waterView[0];
                    topViewIndex = 0;
                }
                else
                {
                    topView.HideEllipse();
                    topView = waterView[topViewIndex + 1];
                    topViewIndex++;
                }
            }
            else topView = waterView[0];
            topView.Init(ColorEnum.red, false,true);
            topView.gameObject.SetActive(true);
            await topView.StartWaterUp(oneWaterTime);
            count--;
        }
        
    }
}
