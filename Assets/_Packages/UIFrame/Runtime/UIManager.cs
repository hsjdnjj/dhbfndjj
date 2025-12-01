using System;
using System.Collections.Generic;
using Rubik_Tools.UIFrame;
using UnityEngine;

namespace Rubik_Tools
{
    [DefaultExecutionOrder(-1)]
    public class UIManager : ManagerBase<UIManager>
    {
        private static Dictionary<string, PanelBase> _panelMap;
        private static Transform _panelsParent;
        public override void Init()
        {
            _panelsParent = new GameObject("UIPanelsRoot").transform;
            _panelMap = new Dictionary<string, PanelBase>();
            ShowPanel(nameof(LoadPanel));
        }

        public static RectTransform FindRectTrans(string rectPath)
        {
            return _panelsParent.Find(rectPath) as RectTransform;
        }
        /// <summary>
        /// 获取UI界面
        /// </summary>
        /// <param name="panelPath">UI界面</param>
        /// <returns></returns>
        public static PanelBase GetPanel(string panelPath)
        {
            // var panelName = panelPath.Split('/').Last().Split('.')[0];
            if (_panelMap.ContainsKey(panelPath))
            {
                return _panelMap[panelPath];
            }
            else
            {
                var uiPrefab = AssetsManager.Instance.LoadAssetImmediate<GameObject>(panelPath);
                if (uiPrefab)
                {
                    var uiPanel = Instantiate(uiPrefab,_panelsParent).GetComponent<PanelBase>();
                    uiPanel.name = uiPanel.name.Replace("(Clone)", "");
                    _panelMap.Add(panelPath, uiPanel);
                    uiPanel.Init();
                    
                    return uiPanel;
                }
                    
                return null;
            }
        }
        
        /// <summary>
        /// 卸载UI界面
        /// </summary>
        /// <param name="panelName">UI界面名</param>
        public static void UnloadPanel(string panelName)
        {
            if (_panelMap.ContainsKey(panelName))
            {
                Destroy(_panelMap[panelName].gameObject);
                _panelMap.Remove(panelName);
            }
        }

        public static void ShowPanel(string panelName, params object[] args)
        {
            GetPanel(GetPanelPath(panelName)).Open(args);
        }

        public static void HidePanel(string panelName)
        {
            GetPanel(GetPanelPath(panelName)).Close();
        }

        public static string GetPanelPath(string panelName)
        {
            return $"{StrConstants.Prefabs.UIPrefabCommonPath}{panelName}{SuffixEnum.prefab.GetSuffixStr()}";
        }

        public static PanelBase GetPanel_Name(string panelPath2)
        {
            var panelPath = GetPanelPath(panelPath2);
            if (_panelMap.ContainsKey(panelPath))
            {
                return _panelMap[panelPath];
            }
            else
            {
                var uiPrefab = AssetsManager.Instance.LoadAssetImmediate<GameObject>(panelPath);
                if (uiPrefab)
                {
                    var uiPanel = Instantiate(uiPrefab, _panelsParent).GetComponent<PanelBase>();
                    uiPanel.name = uiPanel.name.Replace("(Clone)", "");
                    _panelMap.Add(panelPath, uiPanel);
                    uiPanel.Init();

                    return uiPanel;
                }

                return null;
            }
        }
    }
}


