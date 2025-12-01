namespace WaterSort.Core
{
    public class CollectionSlot
    {
        public int SlotId { get; private set; }
        public int TargetTypeId { get; set; }
        public bool IsLocked { get; set; }
        public bool IsCollected { get; private set; }
        public int CollectedTypeId { get; private set; } // 已收集的类型ID
        
        public CollectionSlot(int slotId, int targetTypeId, bool isLocked = false)
        {
            this.SlotId = slotId;
            this.TargetTypeId = targetTypeId;
            this.IsLocked = isLocked;
            this.IsCollected = false;
            this.CollectedTypeId = -1;
        }
        
        public bool CanCollect(int typeId)
        {
            return !IsLocked && !IsCollected && TargetTypeId == typeId;
        }
        
        public void Collect()
        {
            IsCollected = true;
            CollectedTypeId = TargetTypeId; // 保存已收集的类型
        }
        
        public void Reset(int newTargetTypeId)
        {
            IsCollected = false;
            TargetTypeId = newTargetTypeId;
            CollectedTypeId = -1;
        }
    }
}
