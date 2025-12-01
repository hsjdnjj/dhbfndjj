using WaterSort.Core;

namespace WaterSort.ContainerUnlock
{
    /// <summary>
    /// 观看广告解锁条件
    /// 需要手动调用 MarkAdWatched() 来标记广告已观看
    /// </summary>
    public class AdUnlockCondition : IContainerUnlockCondition
    {
        private bool adWatched = false;

        public bool IsMet(GameLogic gameLogic)
        {
            return adWatched;
        }
        
        /// <summary>
        /// 标记广告已观看（由表现层在广告播放完成后调用）
        /// </summary>
        public void MarkAdWatched()
        {
            adWatched = true;
        }

        public string GetDescription()
        {
            return "观看广告解锁";
        }
    }
}
