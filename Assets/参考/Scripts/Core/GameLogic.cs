using System.Collections.Generic;
using System.Linq;
using WaterSort.ContainerUnlock;

namespace WaterSort.Core
{
    public class GameLogic
    {
        private List<Container> containers;
        private MoveRuleSystem moveRules;
        private WinConditionChecker winChecker;
        private Dictionary<int, IContainerUnlockCondition> containerUnlockConditions;
        private CollectionSystem collectionSystem;
        
        private int moveCount = 0;
        
        public event System.Action<int, int, MoveResult> OnElementsMoved;
        public event System.Action<int> OnContainerUnlocked;
        public event System.Action<int, int, int> OnTypeCollected; // slotId, typeId, containerId
        public event System.Action<int, int> OnNewTypeGenerated;
        public event System.Action OnGameWon;
        
        public GameLogic(List<Container> containers, Dictionary<int, IContainerUnlockCondition> unlockConditions = null, CollectionSystem collectionSystem = null)
        {
            this.containers = containers;
            this.moveRules = new MoveRuleSystem();
            this.winChecker = new WinConditionChecker();
            this.containerUnlockConditions = unlockConditions ?? new Dictionary<int, IContainerUnlockCondition>();
            this.collectionSystem = collectionSystem;
            
            if (this.collectionSystem != null)
            {
                this.collectionSystem.OnTypeCollected += (slotId, typeId, containerId) => OnTypeCollected?.Invoke(slotId, typeId, containerId);
                this.collectionSystem.OnNewTypeGenerated += (slotId, typeId) => OnNewTypeGenerated?.Invoke(slotId, typeId);
            }
        }
        
        public bool TryMove(int fromContainerId, int toContainerId)
        {
            var fromContainer = GetContainer(fromContainerId);
            var toContainer = GetContainer(toContainerId);
            
            if (fromContainer == null || toContainer == null) return false;
            
            if (fromContainer.IsContainerLocked || toContainer.IsContainerLocked)
                return false;
            
            var result = moveRules.ExecuteMove(fromContainer, toContainer);
            
            if (result.success)
            {
                moveCount++;
                OnElementsMoved?.Invoke(fromContainerId, toContainerId, result);
                
                CheckAndUnlockContainers();
                CheckAndCollect(toContainer);
                
                if (winChecker.CheckWinCondition(containers))
                {
                    OnGameWon?.Invoke();
                }
            }
            
            return result.success;
        }
        
        public bool TryCollect(int containerId)
        {
            var container = GetContainer(containerId);
            if (container == null || collectionSystem == null) return false;
            
            return collectionSystem.TryCollect(container);
        }
        
        public bool CanCollect(int containerId)
        {
            var container = GetContainer(containerId);
            if (container == null || collectionSystem == null) return false;
            
            return collectionSystem.CanCollect(container);
        }
        
        private void CheckAndCollect(Container container)
        {
            if (collectionSystem != null && container.IsCompleted())
            {
                collectionSystem.TryCollect(container);
            }
        }
        
        public void UnlockElement(int containerId, int elementId)
        {
            var container = GetContainer(containerId);
            if (container == null) return;
            
            foreach (var element in container.elements)
            {
                if (element.ElementId == elementId)
                {
                    element.IsLocked = false;
                    element.LockReason = "";
                    container.OnElementAdded();
                    break;
                }
            }
        }
        
        public void LockElement(int containerId, int elementId, string reason = "")
        {
            var container = GetContainer(containerId);
            if (container == null) return;
            
            foreach (var element in container.elements)
            {
                if (element.ElementId == elementId)
                {
                    element.IsLocked = true;
                    element.LockReason = reason;
                    container.OnElementAdded();
                    break;
                }
            }
        }
        
        public void UnlockByCondition(System.Func<Element, bool> condition)
        {
            foreach (var container in containers)
            {
                foreach (var element in container.elements)
                {
                    if (condition(element) && element.IsLocked)
                    {
                        element.IsLocked = false;
                        element.LockReason = "";
                    }
                }
                container.OnElementAdded();
            }
        }
        
        public void UnlockContainerByAd(int containerId)
        {
            // 找到该容器的解锁条件
            if (containerUnlockConditions.TryGetValue(containerId, out var condition))
            {
                // 如果是广告解锁条件，标记为已观看
                if (condition is AdUnlockCondition adCondition)
                {
                    adCondition.MarkAdWatched();
                    
                    // 手动检查并解锁
                    CheckAndUnlockContainers();
                }
            }
        }
        
        public bool IsAdUnlockContainer(int containerId)
        {
            if (containerUnlockConditions.TryGetValue(containerId, out var condition))
            {
                return condition is AdUnlockCondition;
            }
            return false;
        }
        
        private void CheckAndUnlockContainers()
        {
            foreach (var kvp in containerUnlockConditions)
            {
                int containerId = kvp.Key;
                var condition = kvp.Value;
                
                var container = GetContainer(containerId);
                if (container == null || !container.IsContainerLocked) continue;
                
                if (condition.IsMet(this))
                {
                    container.IsContainerLocked = false;
                    OnContainerUnlocked?.Invoke(containerId);
                }
            }
        }
        
        public int GetCompletedContainerCount()
        {
            return containers.Count(c => c.IsCompleted());
        }
        
        public int GetCompletedContainerCountByType(int typeId)
        {
            return containers.Count(c => c.IsCompleted() && 
                                        c.elements.Count > 0 && 
                                        c.elements.Peek().TypeId == typeId);
        }
        
        public bool IsContainerCompleted(int containerId)
        {
            var container = GetContainer(containerId);
            return container?.IsCompleted() ?? false;
        }
        
        public int GetCollectedElementCountByType(int typeId)
        {
            int count = 0;
            foreach (var container in containers)
            {
                if (container.IsCompleted() && container.elements.Count > 0)
                {
                    if (container.elements.Peek().TypeId == typeId)
                    {
                        count += container.elements.Count;
                    }
                }
            }
            return count;
        }
        
        public int GetMoveCount() => moveCount;
        
        public CollectionSystem GetCollectionSystem() => collectionSystem;
        
        private Container GetContainer(int id) => 
            containers.FirstOrDefault(c => c.ContainerId == id);
    }
}
