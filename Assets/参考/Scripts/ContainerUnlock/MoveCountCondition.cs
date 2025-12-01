namespace WaterSort.ContainerUnlock
{
    public class MoveCountCondition : IContainerUnlockCondition
    {
        public int requiredMoveCount;
        
        public MoveCountCondition(int count)
        {
            this.requiredMoveCount = count;
        }
        
        public bool IsMet(WaterSort.Core.GameLogic gameLogic)
        {
            return gameLogic.GetMoveCount() >= requiredMoveCount;
        }
        
        public string GetDescription()
        {
            return $"移动{requiredMoveCount}次后解锁";
        }
    }
}
