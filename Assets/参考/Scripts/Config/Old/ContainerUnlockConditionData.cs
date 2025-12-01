using UnityEngine;

namespace WaterSort.Config
{
    [System.Serializable]
    public class ContainerUnlockConditionData
    {
        public ConditionType type;
        
        public int requiredCount;
        public int typeId;
        public int[] containerIds;
        
        // 注意：仅在type为All或Any时使用，最多嵌套2-3层
        // 不要创建循环引用（A包含B，B又包含A）
        public ContainerUnlockConditionData[] subConditions = null;
    }
}
