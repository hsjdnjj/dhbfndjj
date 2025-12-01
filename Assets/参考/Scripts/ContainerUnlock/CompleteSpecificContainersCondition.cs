namespace WaterSort.ContainerUnlock
{
    public class CompleteSpecificContainersCondition : IContainerUnlockCondition
    {
        public int[] requiredContainerIds;
        
        public CompleteSpecificContainersCondition(params int[] containerIds)
        {
            this.requiredContainerIds = containerIds;
        }
        
        public bool IsMet(WaterSort.Core.GameLogic gameLogic)
        {
            foreach (var containerId in requiredContainerIds)
            {
                if (!gameLogic.IsContainerCompleted(containerId))
                    return false;
            }
            return true;
        }
        
        public string GetDescription()
        {
            return $"完成容器 {string.Join(", ", requiredContainerIds)}";
        }
    }
}
