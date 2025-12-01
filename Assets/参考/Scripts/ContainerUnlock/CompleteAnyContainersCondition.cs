namespace WaterSort.ContainerUnlock
{
    public class CompleteAnyContainersCondition : IContainerUnlockCondition
    {
        public int requiredCount;
        
        public CompleteAnyContainersCondition(int count)
        {
            this.requiredCount = count;
        }
        
        public bool IsMet(WaterSort.Core.GameLogic gameLogic)
        {
            int completedCount = gameLogic.GetCompletedContainerCount();
            return completedCount >= requiredCount;
        }
        
        public string GetDescription()
        {
            return $"完成任意{requiredCount}个容器";
        }
    }
}
