using System.Collections.Generic;

namespace WaterSort.UnlockStrategies
{
    public interface IUnlockStrategy
    {
        void RefreshMovableStates(Stack<WaterSort.Core.Element> elements);
        int GetMovableTopCount(Stack<WaterSort.Core.Element> elements);
    }
}
