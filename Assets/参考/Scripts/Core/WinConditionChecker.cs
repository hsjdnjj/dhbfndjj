using System.Collections.Generic;

namespace WaterSort.Core
{
    public class WinConditionChecker
    {
        public bool CheckWinCondition(List<Container> containers)
        {
            foreach (var container in containers)
            {
                if (container.elements.Count == 0) continue;
                if (!container.IsCompleted()) return false;
            }
            return true;
        }
    }
}