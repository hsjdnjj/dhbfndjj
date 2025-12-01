using System.Linq;

namespace WaterSort.Core
{
    public class MoveRuleSystem
    {
        public MoveMode currentMode = MoveMode.Batch;
        
        public bool CanMove(Container from, Container to)
        {
            var movableElement = from.GetMovableElement();
            if (movableElement == null) return false;
            
            if (to.IsFull()) return false;
            
            if (to.elements.Count > 0)
            {
                var topElement = to.elements.Peek();
                if (!movableElement.CanMergeWith(topElement))
                    return false;
            }
            
            return true;
        }
        
        public MoveResult ExecuteMove(Container from, Container to)
        {
            switch (currentMode)
            {
                case MoveMode.Single:
                    return ExecuteSingleMove(from, to);
                case MoveMode.Batch:
                    return ExecuteBatchMove(from, to);
                case MoveMode.Smart:
                    return ExecuteSmartMove(from, to);
                default:
                    return new MoveResult { success = false };
            }
        }
        
        public int GetMovableCount(Container from, Container to)
        {
            if (!CanMove(from, to)) return 0;
            
            int continuousUnlockedCount = from.GetUnlockedTopCount();
            int availableSpace = to.GetRemainingCapacity();
            
            return System.Math.Min(continuousUnlockedCount, availableSpace);
        }
        
        private MoveResult ExecuteSingleMove(Container from, Container to)
        {
            if (!CanMove(from, to)) 
                return new MoveResult { success = false };
            
            var element = from.elements.Pop();
            to.elements.Push(element);
            
            from.OnElementRemoved();
            to.OnElementAdded();
            
            return new MoveResult 
            { 
                success = true, 
                movedElements = new System.Collections.Generic.List<Element> { element },
                moveCount = 1
            };
        }
        
        private MoveResult ExecuteBatchMove(Container from, Container to)
        {
            var movedElements = new System.Collections.Generic.List<Element>();
            int moveCount = 0;
            
            int continuousUnlockedCount = from.GetUnlockedTopCount();
            int availableSpace = to.GetRemainingCapacity();
            int actualMoveCount = System.Math.Min(continuousUnlockedCount, availableSpace);
            
            if (actualMoveCount == 0 || !CanMove(from, to))
                return new MoveResult { success = false };
            
            for (int i = 0; i < actualMoveCount; i++)
            {
                if (!CanMove(from, to)) break;
                
                var element = from.elements.Pop();
                to.elements.Push(element);
                movedElements.Add(element);
                moveCount++;
                
                from.OnElementRemoved();
            }
            
            to.OnElementAdded();
            
            return new MoveResult 
            { 
                success = moveCount > 0, 
                movedElements = movedElements,
                moveCount = moveCount
            };
        }
        
        private MoveResult ExecuteSmartMove(Container from, Container to)
        {
            if (to.IsEmpty())
            {
                return ExecuteBatchMove(from, to);
            }
            
            var topElement = to.elements.Peek();
            var fromTopElement = from.GetMovableElement();
            
            if (fromTopElement != null && fromTopElement.CanMergeWith(topElement))
            {
                return ExecuteBatchMove(from, to);
            }
            
            return new MoveResult { success = false };
        }
    }
}
