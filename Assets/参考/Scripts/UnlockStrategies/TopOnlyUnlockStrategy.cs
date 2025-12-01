using System.Collections.Generic;
using System.Linq;

namespace WaterSort.UnlockStrategies
{
    public class TopOnlyUnlockStrategy : IUnlockStrategy
    {
        public void RefreshMovableStates(Stack<WaterSort.Core.Element> elements)
        {
            if (elements.Count == 0) return;
            
            var elementArray = elements.ToArray();
            
            foreach (var element in elementArray)
            {
                element.IsMovable = false;
            }
            
            if (!elementArray[0].IsLocked)
            {
                elementArray[0].IsMovable = true;
            }
        }
        
        public int GetMovableTopCount(Stack<WaterSort.Core.Element> elements)
        {
            if (elements.Count == 0) return 0;
            var topElement = elements.Peek();
            return !topElement.IsLocked ? 1 : 0;
        }
    }
}
