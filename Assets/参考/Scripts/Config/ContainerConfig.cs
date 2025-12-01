
using System;
using System.Numerics;

namespace WaterSort.Config
{
    [Serializable]
    public class ContainerConfig
    {
        public Vector2 position;
        public ContainerLockConfig lockConfig;
        public ElementConfig[] elementConfigs;
    }
}