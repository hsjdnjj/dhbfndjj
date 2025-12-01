using System.Collections.Generic;
using System.Linq;

namespace WaterSort.UnlockStrategies
{
    public class ContinuousUnlockStrategy : IUnlockStrategy
    {
        public void RefreshMovableStates(Stack<WaterSort.Core.Element> elements)
        {
            if (elements.Count == 0) return;
            
            var elementArray = elements.ToArray();
            
            foreach (var element in elementArray)
            {
                element.IsMovable = false;
            }
            
            var topTypeId = elementArray[0].TypeId;
            
            for (int i = 0; i < elementArray.Length; i++)
            {
                var element = elementArray[i];
                
                if (element.IsLocked)
                {
                    break;
                }
                
                if (element.TypeId == topTypeId)
                {
                    element.IsMovable = true;
                }
                else
                {
                    break;
                }
            }
        }
        
        public int GetMovableTopCount(Stack<WaterSort.Core.Element> elements)
        {
            if (elements.Count == 0) return 0;
            
            var elementArray = elements.ToArray();
            var topTypeId = elementArray[0].TypeId;
            int count = 0;
            
            for (int i = 0; i < elementArray.Length; i++)
            {
                var element = elementArray[i];
                
                // 遇到硬锁定的元素就停止
                if (element.IsLocked)
                    break;
                
                // 只要类型相同就可以移动
                if (element.TypeId == topTypeId)
                    count++;
                else
                    break;
            }
            
            return count;
        }
    }
}
