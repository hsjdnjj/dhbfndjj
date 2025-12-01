using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaterSort.Config
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "WaterSort/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        public ContainerConfig[] containerConfigs;
    }
}