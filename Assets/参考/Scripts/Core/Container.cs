using System.Collections.Generic;
using System.Linq;
using WaterSort.UnlockStrategies;

namespace WaterSort.Core
{
    public class Container
    {
        public int MaxCapacity { get; private set; }
        public Stack<Element> elements { get; private set; } = new Stack<Element>();
        public int ContainerId { get; private set; }
        public bool IsContainerLocked { get; set; } = false;
        public string ContainerLockReason { get; set; } = "";
        
        private IUnlockStrategy unlockStrategy;
        
        public Container(int id, int maxCapacity, IUnlockStrategy strategy = null, bool isLocked = false)
        {
            this.ContainerId = id;
            this.MaxCapacity = maxCapacity;
            this.unlockStrategy = strategy ?? new ContinuousUnlockStrategy();
            this.IsContainerLocked = isLocked;
        }
        
        public bool IsUsable() => !IsContainerLocked;
        
        public bool IsFull() => elements.Count >= MaxCapacity;
        
        public bool IsEmpty() => elements.Count == 0;
        
        public int GetRemainingCapacity() => MaxCapacity - elements.Count;
        
        public Element GetMovableElement()
        {
            if (IsContainerLocked) return null;
            if (elements.Count == 0) return null;
            
            var topElement = elements.Peek();
            return topElement.IsMovable ? topElement : null;
        }
        
        public int GetUnlockedTopCount()
        {
            return unlockStrategy.GetMovableTopCount(elements);
        }
        
        public bool IsCompleted()
        {
            if (elements.Count == 0) return false;
            if (elements.Count != MaxCapacity) return false;
            
            var elementArray = elements.ToArray();
            var firstTypeId = elementArray[0].TypeId;
            
            return elementArray.All(e => e.TypeId == firstTypeId);
        }
        
        public bool ContainsType(int typeId)
        {
            return elements.Any(e => e.TypeId == typeId);
        }
        
        public int CountElementsOfType(int typeId)
        {
            return elements.Count(e => e.TypeId == typeId);
        }
        
        public void SetUnlockStrategy(IUnlockStrategy strategy)
        {
            this.unlockStrategy = strategy;
            RefreshUnlockStates();
        }
        
        public void OnElementRemoved()
        {
            RefreshUnlockStates();
            CheckAndUnlockTopElement();
        }
        
        public void OnElementAdded()
        {
            RefreshUnlockStates();
        }
        
        private void CheckAndUnlockTopElement()
        {
            // 移除元素后，检查新的顶部元素是否应该自动解锁
            if (elements.Count > 0)
            {
                var topElement = elements.Peek();
                // 如果顶部元素被锁定，且锁定原因是被遮挡，则自动解锁
                if (topElement.IsLocked && topElement.LockReason.Contains("上层"))
                {
                    topElement.IsLocked = false;
                    topElement.LockReason = "";
                    RefreshUnlockStates();
                }
            }
        }
        
        private void RefreshUnlockStates()
        {
            unlockStrategy.RefreshMovableStates(elements);
        }
    }
}
