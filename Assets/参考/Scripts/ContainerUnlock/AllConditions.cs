using System.Linq;

namespace WaterSort.ContainerUnlock
{
    public class AllConditions : IContainerUnlockCondition
    {
        public IContainerUnlockCondition[] conditions;
        
        public AllConditions(params IContainerUnlockCondition[] conditions)
        {
            this.conditions = conditions;
        }
        
        public bool IsMet(WaterSort.Core.GameLogic gameLogic)
        {
            return conditions.All(c => c.IsMet(gameLogic));
        }
        
        public string GetDescription()
        {
            return "满足所有条件：\n" + string.Join("\n", conditions.Select(c => "- " + c.GetDescription()));
        }
    }
}
