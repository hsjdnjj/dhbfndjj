using System;

namespace WaterSort.Config
{
    [Serializable]
    public class ContainerLockConfig
    {
        public enum LockType
        {
            None,
            WatchAd,
            CompleteAny,
            CompleteType
        }

        public LockType lockType;
        public int targetTypeId; // Used if lockType is CompleteType
        public int requiredCount; // Used if lockType is CompleteType
    }
}