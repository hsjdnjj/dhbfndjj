namespace WaterSort.Config
{
    [System.Serializable]
    public class ContainerSetup
    {
        public int maxCapacity = 4;
        
        public bool isInitiallyLocked = false;
        public string lockReason = "";
        
        public bool useCustomUnlockMode = false;
        public UnlockMode customUnlockMode = UnlockMode.Continuous;
        
        public ElementSetupData[] initialElements;
    }
}
