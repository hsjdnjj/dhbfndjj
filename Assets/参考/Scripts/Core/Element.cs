namespace WaterSort.Core
{
    public class Element
    {
        public int TypeId { get; private set; }
        public int ElementId { get; private set; }
        public bool IsLocked { get; set; } = false;
        public string LockReason { get; set; } = "";
        public bool IsMovable { get; set; } = false;
        
        public Element(int elementId, int typeId, bool isLocked = false)
        {
            this.ElementId = elementId;
            this.TypeId = typeId;
            this.IsLocked = isLocked;
        }
        
        public bool CanMergeWith(Element other)
        {
            return TypeId == other.TypeId;
        }
    }
}
