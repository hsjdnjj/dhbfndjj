using System.Collections.Generic;

namespace WaterSort.Core
{
    public class MoveResult
    {
        public bool success;
        public List<Element> movedElements = new List<Element>();
        public int moveCount;
    }
}
