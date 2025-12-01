using System.Collections.Generic;
using System.Linq;

namespace WaterSort.UnlockStrategies
{
    public class SkipLockedUnlockStrategy : IUnlockStrategy
    {
        public void RefreshMovableStates(Stack<WaterSort.Core.Element> elements)
        {
            if (elements.Count == 0) return;
            
            var elementArray = elements.ToArray();
            
            foreach (var element in elementArray)
            {
                element.IsMovable = !element.IsLocked;
            }
        }
        
        public int GetMovableTopCount(Stack<WaterSort.Core.Element> elements)
        {
            if (elements.Count == 0) return 0;
            
            var elementArray = elements.ToArray();
            
            WaterSort.Core.Element firstUnlocked = null;
            foreach (var element in elementArray)
            {
                if (!element.IsLocked)
                {
                    firstUnlocked = element;
                    break;
                }
            }
            
            if (firstUnlocked == null) return 0;
            
            int count = 0;
            foreach (var element in elementArray)
            {
                if (!element.IsLocked && element.TypeId == firstUnlocked.TypeId)
                    count++;
            }
            
            return count;
        }
    }
}
