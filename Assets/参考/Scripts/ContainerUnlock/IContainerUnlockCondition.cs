namespace WaterSort.ContainerUnlock
{
    public interface IContainerUnlockCondition
    {
        bool IsMet(WaterSort.Core.GameLogic gameLogic);
        string GetDescription();
    }
}
