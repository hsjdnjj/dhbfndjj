using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public static partial class CommonTool
{
    public static bool IsNull(this string str)
    {
        return string.IsNullOrEmpty(str);
    }

    public static bool IsNull<T>(this T ob) where T : Component
    {
        return ob.IsUnityNull();
    }

    public static string GetSuffixStr(this SuffixEnum @suffixEnum)
    {
        return $".{Enum.GetName(typeof(SuffixEnum), @suffixEnum)}";
    }

    #region Raycast
    public static bool RaycastGet<T>(int raycastDistance = 10000) where T : Component
    {
        Ray ray = GameLaunch.Instance.GameConfig.MainCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, raycastDistance))
        {
            if (hit.transform.TryGetComponent<T>(out _))
            {
                return true;
            }
        }
        return false;
    }
    public static bool RaycastGet2D<T>(int raycastDistance = 10000) where T : Component
    {
        Ray ray = GameLaunch.Instance.GameConfig.MainCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);
        Ray2D ray2D = new Ray2D(ray.origin, ray.direction);
        RaycastHit2D hit = Physics2D.Raycast(ray2D.origin, ray2D.direction, raycastDistance);

        if (!hit.collider.IsUnityNull())
        {
            if (hit.transform.TryGetComponent<T>(out _))
            {
                return true;
            }
        }
        return false;
    }

    public static T TRaycastGet2D<T>(int raycastDistance = 10000) where T : Component
    {
        Ray ray = GameLaunch.Instance.GameConfig.MainCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);
        Ray2D ray2D = new Ray2D(ray.origin, ray.direction);
        RaycastHit2D hit = Physics2D.Raycast(ray2D.origin, ray2D.direction, raycastDistance);

        if (!hit.collider.IsUnityNull())
        {
            if (hit.transform.TryGetComponent<T>(out T tempComponent))
            {
                return tempComponent;
            }
        }
        return null;
    }

    private static readonly List<RaycastResult> _raycastResults = new(10); // 对象池复用
    private static PointerEventData _cachedEventData; // 缓存事件数据
    /// <summary>
    /// 是否点击到UI物体
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    public static bool IsClickUIObject(this Vector2 pos)
    {
        if (EventSystem.current == null || !pos.IsValidScreenPosition())
            return false;

        // 复用或创建事件数据
        _cachedEventData ??= new PointerEventData(EventSystem.current);
        _cachedEventData.position = pos;

        // 清空并执行射线检测
        _raycastResults.Clear();
        EventSystem.current.RaycastAll(_cachedEventData, _raycastResults);

        return _raycastResults.Count > 0;
    }

    public static bool IsValidScreenPosition(this Vector2 pos)
    {
        return pos.x >= 0 && pos.x <= Screen.width &&
               pos.y >= 0 && pos.y <= Screen.height;
    }
    #endregion
    #region ConvertPos
    /// <summary>
    /// 世界坐标转为UI坐标
    /// </summary>
    /// <param name="position"></param>
    /// <param name="canvas"></param>
    /// <returns></returns>
    public static Vector2 WorldPosToUIPos(this Vector3 pos, RectTransform canvas)
    {
        Vector2 ScreenPoint = GameLaunch.Instance.GameConfig.MainCamera.WorldToScreenPoint(pos);
        Vector2 ScreenSize = new(Screen.width, Screen.height);
        ScreenPoint -= ScreenSize * 0.5f;
        Vector2 anchorPos = ScreenPoint / ScreenSize * canvas.sizeDelta;
        return anchorPos;
    }

    /// <summary>
    /// 屏幕坐标转为UI坐标
    /// </summary>
    /// <param name="screenPos"></param>
    /// <param name="canvas"></param>
    /// <returns></returns>
    public static Vector2 ScreenPosToUGUIPos(Vector2 screenPos, RectTransform canvas)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas,
            screenPos,
            null, // 使用Canvas的默认Camera（Overlay模式传null）
            out Vector2 localPos
        );
        return localPos;
    }
    #endregion

    #region Enum
    public static T GetEnumFromStr<T>(this string enumStr) where T : Enum
    {
        return (T)Enum.Parse(typeof(T), enumStr);
    }
    public static ColorEnum GetEnumFromIndex(this int index) 
    {
        if (Enum.IsDefined(typeof(ColorEnum), index))
        {
            return (ColorEnum)index;
        }
        return ColorEnum.none;
    }
    #endregion
    #region Dotween
    public static void TweenFloat(float startValue, float targetValue, float duration, Action<float> actionTemp, Ease easeType = Ease.Linear)
    {
        DOTween.To(
            () => startValue,
            x => actionTemp(x),
            targetValue,
            duration
        ).SetEase(easeType);
    }
    public static void TweenInt(int startValue, int targetValue, float duration, Action<float> actionTemp, Ease easeType = Ease.Linear)
    {
        DOTween.To(
            () => startValue,
            x => actionTemp(x),
            targetValue,
            duration
        ).SetEase(easeType);
    }
    #endregion
    #region Other
    public static string NumberToChineseFull(int num)
    {
        if (num == 0) return "零";
        if (num < 0 || num > 9999) return "Error";

        string[] digits = { "零", "一", "二", "三", "四", "五", "六", "七", "八", "九" };
        string[] units = { "", "十", "百", "千" };

        StringBuilder result = new StringBuilder();
        int unitIndex = 0;

        while (num > 0)
        {
            int currentDigit = num % 10;
            if (currentDigit != 0)
            {
                result.Insert(0, units[unitIndex]);
                result.Insert(0, digits[currentDigit]);
            }
            else if (result.Length > 0 && result[0] != '十')
            {
                result.Insert(0, "零");
            }

            num /= 10;
            unitIndex++;
        }

        return result.ToString().Replace("零十", "零").TrimEnd('零');
    }

    /// <summary>
    /// stringList转intList
    /// </summary>
    /// <param name="source"></param>
    /// <param name="skipInvalid"></param>
    /// <returns></returns>
    public static List<int> ToIntList(this List<string> source,
                                 bool skipInvalid = true)
    {
        return source
            .Select(s => new { Success = int.TryParse(s, out int val), Value = val })
            .Where(x => x.Success)
            .Select(x => x.Value)
            .ToList();
    }

    public static List<float> ToFloatList(this List<string> source)
    {
        return source
            .Select(s => new { Success = float.TryParse(s, out float val), Value = val })
            .Where(x => x.Success)
            .Select(x => x.Value)
            .ToList();
    }
    public static RaycastHit2D GetHitInfo2D(Vector2 vector2Dir)
    {
        return Physics2D.Raycast(GameLaunch.Instance.GameConfig.MainCamera.ScreenToWorldPoint(Input.mousePosition),
            vector2Dir);
    }

    public static RaycastHit2D GetHitInfo2D(Vector2 orignalPos,Vector2 vector2Dir,float dis, int layerMask)
    {
#if UNITY_EDITOR
        Debug.DrawLine(orignalPos, orignalPos + vector2Dir,Color.blue,2);
#endif
        return Physics2D.Raycast(orignalPos,vector2Dir, dis, 1<<layerMask);
    }

    public static Collider2D[] GetBoxHitInfo(Vector2 orignalPos, Vector2 size, float angle,int layerMask)
    {
        return Physics2D.OverlapBoxAll(orignalPos, size, angle, 1<<layerMask);
    }
    #endregion

    #region animationHash
    private static int selectUpHash =0 ;
    private static int selecDownHash = 0;
    private static int sealingBottlesHash = 0;
    private static int idleBottlesHash = 0;

    public static int SelectUpHash
    {
        get
        {
            if(selectUpHash == 0)
            {
                selectUpHash = Animator.StringToHash("SelectUp");
            }
            return selectUpHash;
        }
    }

    public static int SelecDownHash
    {
        get
        {
            if (selecDownHash == 0)
            {
                selecDownHash = Animator.StringToHash("SelectDown");
            }
            return selecDownHash;
        }
    }

    public static int SealingBottlesHash
    {
        get
        {
            if (sealingBottlesHash == 0)
            {
                sealingBottlesHash = Animator.StringToHash("SealingBottles");
            }
            return sealingBottlesHash;
        }
    }

    public static int IdleBottlesHash
    {
        get
        {
            if (idleBottlesHash == 0)
            {
                idleBottlesHash = Animator.StringToHash("Idle");
            }
            return idleBottlesHash;
        }
    }
    #endregion
}
