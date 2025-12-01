using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using WaterSort.Core;
using WaterSort.UnlockStrategies;
using WaterSort.ContainerUnlock;

namespace WaterSort.Config
{
    [CreateAssetMenu(fileName = "LevelData", menuName = "WaterSort/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("游戏规则")]
        public UnlockMode unlockMode = UnlockMode.Continuous;
        public MoveMode moveMode = MoveMode.Batch;
        
        [Header("容器配置")]
        public ContainerSetup[] containers;
        
        [Header("容器解锁规则")]
        public ContainerUnlockConfig[] containerUnlockConfigs;
        
        private int elementIdCounter = 0;
        
        public List<Container> GenerateLogicalLevel()
        {
            elementIdCounter = 0;
            var containerList = new List<Container>();
            var defaultStrategy = CreateUnlockStrategy(unlockMode);
            
            for (int i = 0; i < containers.Length; i++)
            {
                var setup = containers[i];
                var strategy = setup.useCustomUnlockMode 
                    ? CreateUnlockStrategy(setup.customUnlockMode) 
                    : defaultStrategy;
                
                var container = new Container(
                    i, 
                    setup.maxCapacity, 
                    strategy, 
                    setup.isInitiallyLocked
                );
                
                container.ContainerLockReason = setup.lockReason;
                
                if (setup.initialElements != null)
                {
                    foreach (var elementData in setup.initialElements.Reverse())
                    {
                        var element = new Element(
                            GetNextElementId(), 
                            elementData.typeId, 
                            elementData.isLocked
                        );
                        element.LockReason = elementData.lockReason;
                        container.elements.Push(element);
                    }
                }
                
                container.OnElementAdded();
                containerList.Add(container);
            }
            
            return containerList;
        }
        
        public CollectionSystem CreateCollectionSystem()
        {
            var allTypeIds = GetAllElementTypeIdsWithCounts();
            if (allTypeIds.Count == 0)
                return null;
            
            Debug.Log($"<color=cyan>=== 收集系统初始化 ===</color>");
            Debug.Log($"<color=cyan>所有需要收集的容器类型: [{string.Join(", ", allTypeIds)}]</color>");
            
            // 随机打乱类型顺序作为类型池（注意：可能有重复类型）
            var typePool = new List<int>(allTypeIds);
            for (int i = typePool.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int temp = typePool[i];
                typePool[i] = typePool[j];
                typePool[j] = temp;
            }
            
            Debug.Log($"<color=cyan>随机打乱后的类型池（含重复）: [{string.Join(", ", typePool)}]</color>");
            
            // 创建固定2个槽位，初始从类型池中取类型分配
            var slots = new List<CollectionSlot>();
            int slotCount = Mathf.Min(2, allTypeIds.Count);
            
            for (int i = 0; i < slotCount; i++)
            {
                // 从池子中取一个类型
                int initialType = -1;
                if (typePool.Count > 0)
                {
                    initialType = typePool[0];
                    typePool.RemoveAt(0);
                }
                
                var slot = new CollectionSlot(i, initialType, false);
                slots.Add(slot);
                Debug.Log($"<color=cyan>槽位{i} 初始类型: {initialType}</color>");
            }
            
            Debug.Log($"<color=cyan>剩余类型池: [{string.Join(", ", typePool)}]</color>");
            Debug.Log($"<color=cyan>===================</color>");
            
            // 类型生成器：从池子中继续取类型
            System.Func<int> newTypeGenerator = () =>
            {
                if (typePool.Count > 0)
                {
                    var nextType = typePool[0];
                    typePool.RemoveAt(0);
                    Debug.Log($"<color=cyan>从类型池取出新类型: {nextType}，剩余: [{string.Join(", ", typePool)}]</color>");
                    return nextType;
                }
                Debug.Log($"<color=cyan>类型池已空，返回-1</color>");
                return -1; // 池子空了
            };
            
            return new CollectionSystem(slots, newTypeGenerator);
        }
        
        private List<int> GetAllElementTypeIdsWithCounts()
        {
            var typeIdCount = new Dictionary<int, int>();
            
            if (containers != null)
            {
                foreach (var container in containers)
                {
                    if (container.initialElements != null)
                    {
                        foreach (var element in container.initialElements)
                        {
                            if (!typeIdCount.ContainsKey(element.typeId))
                                typeIdCount[element.typeId] = 0;
                            typeIdCount[element.typeId]++;
                        }
                    }
                }
            }
            
            Debug.Log($"<color=magenta>=== 类型统计 ===</color>");
            
            var typeList = new List<int>();
            
            foreach (var kvp in typeIdCount)
            {
                int typeId = kvp.Key;
                int count = kvp.Value;
                
                var maxCapacity = GetMaxCapacityForType(typeId);
                
                // 计算可以完成几个容器
                int completableContainers = count / maxCapacity;
                
                Debug.Log($"<color=magenta>类型{typeId}: 总数={count}, 容量={maxCapacity}, 可完成容器数={completableContainers}</color>");
                
                // 为每个可完成的容器添加一个类型到列表
                for (int i = 0; i < completableContainers; i++)
                {
                    typeList.Add(typeId);
                }
            }
            
            Debug.Log($"<color=magenta>需要收集的容器总数: {typeList.Count}</color>");
            Debug.Log($"<color=magenta>===================</color>");
            
            return typeList;
        }
        
        private List<int> GetAllElementTypeIds()
        {
            var typeIdCount = new Dictionary<int, int>();
            
            if (containers != null)
            {
                foreach (var container in containers)
                {
                    if (container.initialElements != null)
                    {
                        foreach (var element in container.initialElements)
                        {
                            if (!typeIdCount.ContainsKey(element.typeId))
                                typeIdCount[element.typeId] = 0;
                            typeIdCount[element.typeId]++;
                        }
                    }
                }
            }
            
            Debug.Log($"<color=magenta>=== 类型统计 ===</color>");
            foreach (var kvp in typeIdCount)
            {
                Debug.Log($"<color=magenta>类型{kvp.Key}: 总数={kvp.Value}</color>");
            }
            
            var completableTypes = new List<int>();
            
            foreach (var kvp in typeIdCount)
            {
                int typeId = kvp.Key;
                int count = kvp.Value;
                
                var maxCapacity = GetMaxCapacityForType(typeId);
                
                Debug.Log($"<color=magenta>类型{typeId}: 总数={count}, 最大容量={maxCapacity}, 可完成={(count >= maxCapacity ? "是" : "否")}</color>");
                
                // 只要这个类型能完成至少1个容器，就加入列表（不重复）
                if (maxCapacity > 0 && count >= maxCapacity)
                {
                    completableTypes.Add(typeId);
                }
            }
            
            Debug.Log($"<color=magenta>===================</color>");
            
            return completableTypes;
        }
        
        private int GetMaxCapacityForType(int typeId)
        {
            if (containers == null) return 0;
            
            int maxCapacity = 0;
            foreach (var container in containers)
            {
                if (container.initialElements != null)
                {
                    bool hasType = container.initialElements.Any(e => e.typeId == typeId);
                    if (hasType && container.maxCapacity > maxCapacity)
                    {
                        maxCapacity = container.maxCapacity;
                    }
                }
            }
            
            return maxCapacity > 0 ? maxCapacity : 4;
        }
        
        public Dictionary<int, IContainerUnlockCondition> CreateUnlockConditions()
        {
            var unlockMap = new Dictionary<int, IContainerUnlockCondition>();
            
            if (containerUnlockConfigs != null)
            {
                foreach (var config in containerUnlockConfigs)
                {
                    var condition = CreateCondition(config.condition);
                    foreach (var containerId in config.targetContainerIds)
                    {
                        unlockMap[containerId] = condition;
                    }
                }
            }
            
            return unlockMap;
        }
        
        private IContainerUnlockCondition CreateCondition(ContainerUnlockConditionData data)
        {
            if (data == null) return null;
            
            switch (data.type)
            {
                case ConditionType.CompleteAny:
                    return new CompleteAnyContainersCondition(data.requiredCount);
                    
                case ConditionType.CompleteType:
                    return new CompleteTypeContainersCondition(data.typeId, data.requiredCount);
                    
                case ConditionType.CompleteSpecific:
                    return new CompleteSpecificContainersCondition(data.containerIds);
                    
                case ConditionType.CollectTypeElements:
                    return new CollectTypeElementsCondition(data.typeId, data.requiredCount);
                    
                case ConditionType.MoveCount:
                    return new MoveCountCondition(data.requiredCount);
                    
                case ConditionType.WatchAd:
                    return new AdUnlockCondition();
                    
                case ConditionType.All:
                    if (data.subConditions != null)
                    {
                        var allConditions = data.subConditions.Select(CreateCondition).ToArray();
                        return new AllConditions(allConditions);
                    }
                    return null;
                    
                case ConditionType.Any:
                    if (data.subConditions != null)
                    {
                        var anyConditions = data.subConditions.Select(CreateCondition).ToArray();
                        return new AnyCondition(anyConditions);
                    }
                    return null;
                    
                default:
                    return null;
            }
        }
        
        private IUnlockStrategy CreateUnlockStrategy(UnlockMode mode)
        {
            switch (mode)
            {
                case UnlockMode.TopOnly:
                    return new TopOnlyUnlockStrategy();
                case UnlockMode.Continuous:
                    return new ContinuousUnlockStrategy();
                case UnlockMode.SkipLocked:
                    return new SkipLockedUnlockStrategy();
                default:
                    return new ContinuousUnlockStrategy();
            }
        }
        
        private int GetNextElementId() => elementIdCounter++;
    }
}
