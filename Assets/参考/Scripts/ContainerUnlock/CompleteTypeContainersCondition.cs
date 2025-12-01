namespace WaterSort.ContainerUnlock
{
    public class CompleteTypeContainersCondition : IContainerUnlockCondition
    {
        public int typeId;
        public int requiredCount;
        
        public CompleteTypeContainersCondition(int typeId, int count)
        {
            this.typeId = typeId;
            this.requiredCount = count;
        }
        
        public bool IsMet(WaterSort.Core.GameLogic gameLogic)
        {
            int completedCount = gameLogic.GetCompletedContainerCountByType(typeId);
            return completedCount >= requiredCount;
        }
        
        public string GetDescription()
        {
            return $"完成{requiredCount}个类型{typeId}的容器";
        }
    }
}
