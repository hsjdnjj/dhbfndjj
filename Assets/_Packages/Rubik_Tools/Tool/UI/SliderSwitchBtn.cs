using DG.Tweening;
using Rubik_Tools;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SliderSwitchBtn : Button
{
    private Image _mask;
    private RectTransform _knobRect;
    private Action _onPointerDown;
    private float _maxValue;
    public bool isShow;
    private float _durationTime = 0.2f;
    [SerializeField]
    private GameObject openWord;
    [SerializeField]
    private GameObject offWord;

    public Action OnPointerDownAction
    {
        get => _onPointerDown;
        set => _onPointerDown = value;
    }


    protected override void Awake()
    {
        _mask = this.transform.Find("mask").GetComponent<Image>();
        _knobRect = this.transform.Find("knob").GetComponent<RectTransform>();
        _maxValue = this.transform.GetComponent<RectTransform>().sizeDelta.x-20;
    }

    public void InitSet(bool @active)
    {
        isShow = @active;
        if (isShow)
        {
            OpenAnim();
        }
        else
        {
            CloseAnim();
        }
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (!interactable) return;
        isShow = !isShow;
        if (isShow)
        {
            OpenAnim();
        }
        else
        {
            CloseAnim();
        }
        _onPointerDown?.Invoke();
        VibratorManager.Trigger(HapticTypes.Selection);
    }
    private void OpenAnim()
    {
        DOTween.To(
            () => 0.0f,
            value => {
                _mask.fillAmount = value;
                _knobRect.anchoredPosition = new Vector2(value*_maxValue,0);
            },
            1.0f,
            _durationTime
        ).SetEase(Ease.Linear);
        SetWordActive(true);

    }
    private void SetWordActive(bool open)
    {
        openWord.SetActive(open);
        offWord.SetActive(!open);
    }
    private void  CloseAnim()
    {
        DOTween.To(
    () => 1.0f,
    value =>
    {
        _mask.fillAmount = value;
        var tempNum = value * _maxValue;
        tempNum = tempNum < 40 ? 40 : tempNum;
        _knobRect.anchoredPosition = new Vector2(tempNum, 0);
    },
    0.0f,
    _durationTime).SetEase(Ease.Linear);
        SetWordActive(false);

    }

}
