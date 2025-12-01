using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WaterSort.Core
{
    public class CollectionSystem
    {
        private List<CollectionSlot> slots;
        private System.Func<int> newTypeGenerator;
        
        public event System.Action<int, int, int> OnTypeCollected; // slotId, typeId, containerId
        public event System.Action<int, int> OnNewTypeGenerated;
        
        public CollectionSystem(List<CollectionSlot> slots, System.Func<int> newTypeGenerator = null)
        {
            this.slots = slots;
            this.newTypeGenerator = newTypeGenerator;
        }
        
        public bool TryCollect(Container container)
        {
            if (!container.IsCompleted()) return false;
            
            var typeId = container.elements.Peek().TypeId;
            
            var matchingSlot = slots.FirstOrDefault(s => s.CanCollect(typeId));
            if (matchingSlot == null)
            {
                Debug.Log($"<color=orange>尝试收集类型{typeId}的容器{container.ContainerId}，但没有匹配的槽位</color>");
                return false;
            }
            
            Debug.Log($"<color=green>收集类型{typeId}的容器{container.ContainerId} → 槽位{matchingSlot.SlotId}</color>");
            
            matchingSlot.Collect();
            OnTypeCollected?.Invoke(matchingSlot.SlotId, typeId, container.ContainerId);
            
            if (newTypeGenerator != null)
            {
                var newTypeId = newTypeGenerator();
                if (newTypeId >= 0) // 只有当还有剩余类型时才重置
                {
                    Debug.Log($"<color=green>槽位{matchingSlot.SlotId} 收集完类型{typeId}后，切换到新类型{newTypeId}</color>");
                    matchingSlot.Reset(newTypeId);
                    OnNewTypeGenerated?.Invoke(matchingSlot.SlotId, newTypeId);
                }
                else
                {
                    // 没有更多类型了，槽位保持已收集状态
                    Debug.Log($"<color=yellow>槽位 {matchingSlot.SlotId} 已完成，没有更多目标类型</color>");
                }
            }
            
            return true;
        }
        
        public bool CanCollect(Container container)
        {
            if (!container.IsCompleted()) return false;
            
            var typeId = container.elements.Peek().TypeId;
            return slots.Any(s => s.CanCollect(typeId));
        }
        
        public CollectionSlot GetSlot(int slotId)
        {
            return slots.FirstOrDefault(s => s.SlotId == slotId);
        }
        
        public List<CollectionSlot> GetAllSlots()
        {
            return slots;
        }
        
        public int GetCollectedCount()
        {
            return slots.Count(s => s.IsCollected);
        }
    }
}
