using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace WaterSort.Config.Editor
{
    [CustomPropertyDrawer(typeof(ContainerUnlockConditionData))]
    public class ContainerUnlockConditionDataDrawer : PropertyDrawer
    {
        private const int MAX_DEPTH = 5;
        private static HashSet<object> visitedObjects = new HashSet<object>();
        
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            // 检测深度
            int depth = GetNestingDepth(property);
            if (depth > MAX_DEPTH)
            {
                return EditorGUIUtility.singleLineHeight * 2;
            }
            
            return EditorGUI.GetPropertyHeight(property, label, true);
        }
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            int depth = GetNestingDepth(property);
            
            if (depth > MAX_DEPTH)
            {
                EditorGUI.HelpBox(position, 
                    $"嵌套深度超过限制 ({depth}/{MAX_DEPTH})！请检查是否有循环引用", 
                    MessageType.Error);
                return;
            }
            
            EditorGUI.PropertyField(position, property, label, true);
        }
        
        private int GetNestingDepth(SerializedProperty property)
        {
            int depth = 0;
            string path = property.propertyPath;
            
            // 计算subConditions出现的次数
            int index = 0;
            while ((index = path.IndexOf("subConditions", index)) != -1)
            {
                depth++;
                index += "subConditions".Length;
            }
            
            return depth;
        }
    }
    
    [CustomEditor(typeof(LevelData))]
    public class LevelDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            LevelData levelData = (LevelData)target;
            
            // 添加验证按钮
            if (GUILayout.Button("验证解锁条件配置"))
            {
                ValidateUnlockConditions(levelData);
            }
            
            EditorGUILayout.Space();
            DrawDefaultInspector();
        }
        
        private void ValidateUnlockConditions(LevelData levelData)
        {
            if (levelData.containerUnlockConfigs == null)
            {
                Debug.Log("没有解锁条件配置");
                return;
            }
            
            bool hasError = false;
            foreach (var config in levelData.containerUnlockConfigs)
            {
                if (config.condition != null)
                {
                    int depth = CheckDepth(config.condition, 0, new HashSet<ContainerUnlockConditionData>());
                    if (depth > 5)
                    {
                        Debug.LogError($"检测到过深的嵌套 (深度: {depth})，可能有循环引用！");
                        hasError = true;
                    }
                }
            }
            
            if (!hasError)
            {
                Debug.Log("✓ 解锁条件配置验证通过");
            }
        }
        
        private int CheckDepth(ContainerUnlockConditionData condition, int currentDepth, HashSet<ContainerUnlockConditionData> visited)
        {
            if (condition == null) return currentDepth;
            
            // 检测循环引用
            if (visited.Contains(condition))
            {
                Debug.LogError("检测到循环引用！");
                return 999;
            }
            
            visited.Add(condition);
            
            int maxDepth = currentDepth;
            if (condition.subConditions != null)
            {
                foreach (var sub in condition.subConditions)
                {
                    if (sub != null)
                    {
                        int subDepth = CheckDepth(sub, currentDepth + 1, new HashSet<ContainerUnlockConditionData>(visited));
                        maxDepth = Mathf.Max(maxDepth, subDepth);
                    }
                }
            }
            
            return maxDepth;
        }
    }
}
