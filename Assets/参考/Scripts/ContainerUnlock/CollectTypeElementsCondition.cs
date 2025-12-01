namespace WaterSort.ContainerUnlock
{
    public class CollectTypeElementsCondition : IContainerUnlockCondition
    {
        public int typeId;
        public int requiredCount;
        
        public CollectTypeElementsCondition(int typeId, int count)
        {
            this.typeId = typeId;
            this.requiredCount = count;
        }
        
        public bool IsMet(WaterSort.Core.GameLogic gameLogic)
        {
            int collectedCount = gameLogic.GetCollectedElementCountByType(typeId);
            return collectedCount >= requiredCount;
        }
        
        public string GetDescription()
        {
            return $"收集{requiredCount}个类型{typeId}的元素";
        }
    }
}
