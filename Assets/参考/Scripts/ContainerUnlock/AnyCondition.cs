using System.Linq;

namespace WaterSort.ContainerUnlock
{
    public class AnyCondition : IContainerUnlockCondition
    {
        public IContainerUnlockCondition[] conditions;
        
        public AnyCondition(params IContainerUnlockCondition[] conditions)
        {
            this.conditions = conditions;
        }
        
        public bool IsMet(WaterSort.Core.GameLogic gameLogic)
        {
            return conditions.Any(c => c.IsMet(gameLogic));
        }
        
        public string GetDescription()
        {
            return "满足任一条件：\n" + string.Join("\n", conditions.Select(c => "- " + c.GetDescription()));
        }
    }
}
