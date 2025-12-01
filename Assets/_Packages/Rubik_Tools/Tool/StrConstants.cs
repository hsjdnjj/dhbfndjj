using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class StrConstants
{

    #region CommonStr
    public const string TrueStr = "true";
    public const string FalseStr = "false";
    public const string TipTimer = "TipTimer";
    public const string AchieveMax = "MAX";
    public const string NULLKEY = "";
    public const string VersionStr = "VersionStr";

    #endregion
    public static class AudioClipPath
    {
        public const string Bgm = "Assets/_Res/AssetsBundle/MainBundle/Audios/bgm.mp3";
        public const string Click = "Assets/_Res/AssetsBundle/MainBundle/Audios/Click.ogg";
        public const string PopUp = "Assets/_Res/AssetsBundle/MainBundle/Audios/PopUp.wav";
        public const string Trigger = "Assets/_Res/AssetsBundle/MainBundle/Audios/Trigger.wav";
        public const string Sell = "Assets/_Res/AssetsBundle/MainBundle/Audios/Sell.wav";
        public const string Upgrade = "Assets/_Res/AssetsBundle/MainBundle/Audios/Upgrade.mp3";
        public const string Coin = "Assets/_Res/AssetsBundle/MainBundle/Audios/Coin.mp3";
        public const string Pointer = "Assets/_Res/AssetsBundle/MainBundle/Audios/Pointer.mp3";
        public const string MoveOut = "Assets/_Res/AssetsBundle/MainBundle/Audios/MoveOut.mp3";
        public const string IceBreak = "Assets/_Res/AssetsBundle/MainBundle/Audios/IceBreak.mp3"; 
        public const string Chain = "Assets/_Res/AssetsBundle/MainBundle/Audios/Chain.mp3"; 
        public const string Fail = "Assets/_Res/AssetsBundle/MainBundle/Audios/fail.mp3"; 
        public const string Victory = "Assets/_Res/AssetsBundle/MainBundle/Audios/victory.mp3";
        public const string Ice = "Assets/_Res/AssetsBundle/MainBundle/Audios/Ice.mp3"; 
        public const string BagCompeleted = "Assets/_Res/AssetsBundle/MainBundle/Audios/BagCompeleted.mp3";
        public const string Random = "Assets/_Res/AssetsBundle/MainBundle/Audios/Random.mp3"; 
        public const string SelectCup = "Assets/_Res/AssetsBundle/MainBundle/Audios/SelectCup.mp3";
        public const string Fly = "Assets/_Res/AssetsBundle/MainBundle/Audios/Fly.mp3";

        public static List<string> WaterList = new List<string>()
        {
             "Assets/_Res/AssetsBundle/MainBundle/Audios/water1.mp3",
             "Assets/_Res/AssetsBundle/MainBundle/Audios/water2.mp3",
             "Assets/_Res/AssetsBundle/MainBundle/Audios/water3.mp3",
             "Assets/_Res/AssetsBundle/MainBundle/Audios/water4.mp3"
        };
    }

    public static class Prefabs
    {
        public const string UIPrefabCommonPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/UI/";
        public const string TipPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/UI/Tip.prefab"; 
        public const string CoinFlyPrefab = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/UI/Coin.prefab"; 
        public const string EnergyFlyPrefab = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/UI/Energy.prefab"; 
        public const string MapCommonPath = "Assets/_Res/AssetsBundle/MainBundle/Map/";
        public const string LevelTimeStrPath = "Assets/_Res/AssetsBundle/MainBundle/Map/TimerJson.txt";
        public const string CameraSizePath = "Assets/_Res/AssetsBundle/MainBundle/Map/CameraSize.txt";
        public const string LevelDataPath = "Assets/_Res/AssetsBundle/MainBundle/JsonRes/JM/lv"; 
        public const string LevelConfig = "Assets/_Res/AssetsBundle/MainBundle/JsonRes/LevelConfig.txt"; 
        public const string FloorBgPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/FloorBg.prefab";
        public const string LevelMapCommonPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/Level/Level";
        public const string PropsObPrefabPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/PropsOb.prefab";
        public const string SpecialWordsPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/SpecialWordsOb.prefab";
        public const string MoveItemPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/MoveItem.prefab"; 
        public const string KeyPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/KeyPath.prefab"; 
        public const string BottlePath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/Bottle.prefab"; 
        public const string EnvironmentPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/Environment.prefab"; 
        public const string LiquidPourLinePath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/LiquidPourLine.prefab"; 
        public const string WaterPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/Water.prefab"; 
        public const string BagViewPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/BagView.prefab"; 
        public const string AuidoObPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/AuidoOb.prefab"; 
        public const string CompeletedContainerPath = "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/CompeletedContainer.prefab";
        public static List<string> FencesPathList = new List<string>()
        {
            "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/Floor.prefab",
            "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/FencesTop.prefab",
            "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/FencesDown.prefab",
            "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/FencesLeft.prefab",
            "Assets/_Res/AssetsBundle/MainBundle/Prefabs/Game/FencesRight.prefab",
        };
        public const string CommonPath = "Assets/_Res/AssetsBundle/MainBundle/";
        public const string CommonGameSpritePath = "Assets/_Res/AssetsBundle/MainBundle/Sprites/Game/";
    }

    public static class Sprite
    {
        public const string AnimalsSpritePath = "Assets/_Res/AssetsBundle/MainBundle/Sprites/AnimalsSprite/";
        public const string LockSpritePath = "Assets/_Res/AssetsBundle/MainBundle/Sprites/Other/Lock.sprite";
        public const string KeySpritePath = "Assets/_Res/AssetsBundle/MainBundle/Sprites/Other/Key.sprite";
        public const string DiffcultyTitleBgPath = "Assets/_Res/AssetsBundle/MainBundle/Sprites/Other/GameTitle.sprite"; 
        public const string LevelBgBgPath = "Assets/_Res/AssetsBundle/MainBundle/Sprites/Other/LevelBg.sprite"; 
        public static List<string> SpecialWordsList = new List<string>()
        {
            "Assets/_Res/AssetsBundle/MainBundle/Sprites/AnimalsSprite/zi0.sprite",
            "Assets/_Res/AssetsBundle/MainBundle/Sprites/AnimalsSprite/zi1.sprite",
            "Assets/_Res/AssetsBundle/MainBundle/Sprites/AnimalsSprite/zi2.sprite",
            "Assets/_Res/AssetsBundle/MainBundle/Sprites/AnimalsSprite/zi3.sprite",
        };
    }

    public static class BundlesPathName
    {
        public const string LoadingBundle = ".";
        public const string MainBundle = ".";
    }

    public static class Identifier
    {
        public const string Dian = ".";
        public const string FenHao = ";";
        public const string MaoHao = ":";
        public const string Comma = ",";
        public const string Add = "+";
    }
}

public static class EventNameStr
{
    public const string PlaySFX = "PlaySFX";
    public const string GameStart = "GameStart";
    public const string GameCommonVictory = "GameCommonVictory";
    public const string GameStartChallenge = "GameStartChallenge";
    public const string TriggerStartTimer = "TriggerStartTimer"; 
    public const string AdjustCamera = "AdjustCamera";
    public const string NextLevel = "NextLevel";
    public const string AddTime = "AddTime";
    public const string FrozenTime = "FrozenTime";
    public const string TimeOut = "TimeOut";
    public const string DectContainer = "DectContainer";
    public const string AddAnimal = "AddAnimal";
    public const string RemoveAnimal = "RemoveAnimal";
    public const string RemoveAnimalSingle = "RemoveAnimalSingle";
    public const string GetKeyEvent = "GetKeyEvent";
    public const string UsePropsItem = "UsePropsItem";
    public const string UpdateSignIn = "UpdateSignIn"; 
    public const string CloseAdsEvent = "CloseAdsEvent"; 
    public const string FlyTimerEvent = "FlyTimerEvent"; 
    public const string ShowDisInfo = "ShowDisInfo";
    public const string ShowMaskAnimation = "ShowMaskAnimation"; 
    public const string HideMask = "HideMask";
    public const string BackHomeEvent = "BackHomeEvent";
    public const string UnlockBag = "UnlockBag";
    public const string BackPopUpEvent = "BackPopUpEvent";
    public const string AddNewEmptyBottle = "AddNewEmptyBottle";
    public const string RandomPopUp = "RandomPopUp";
    public const string RandomPopUpCompeleted = "RandomPopUpCompeleted"; 
    public const string CreatBag = "CreatBag"; 
    public const string CheckCollectWater = "CheckCollectWater";
    public const string BackPopEnable = "BackPopEnable";
    public const string BackPopUnenable = " BackPopUnenable";

}

public static class MethodNameStr
{
    public static string ShowTip = "ShowTip";
    public static string FlyTimer = "FlyTimer";
    public static string ShowPopUp = "ShowPopUp"; 
    public static string OnclickDayUI = "OnclickDayUI";
    public static string ChangeInterctable = "ChangeInterctable";
    public static string ActiveAddPopUp = "ActiveAddPopUp";
    public static string ActiveRandomPopUp = "ActiveRandomPopUp";
}

public static class SaveDataKey_Time
{
    public static string StartTimeKey = "StartTimeKey";
    public static string TargetEndTimeKey = "TargetEndTimeKey";
    public static string TestOffsetHours = "TestOffsetHours";
    public static string TimerKeysKey = "TimerKeysKey";
    public static string TimeToZeroKey = "TimeToZeroKey";
    public static string EnergyCountTime = "EnergyCountTime";
    public static string GameTimeKey = "GameTimeKey";
}

public static class CommonKey
{
    public static string GameUpdateTipKey = "SYS_MSG_TYPE_WHATS_NEW";
    public static string RankUpdateTipKey = "SYS_MSG_TYPE_RANK";
}

public static class AnimationNameStr
{
    public static string VicOpen = "VicOpen";
    public static string UIOPen = "PopUpShow";
    public static string FingerAnim = "FingerAnim";
    public static string UIClose = "CloseAnim";
    public static string Ep1Anim = "Ep1Anim"; 
    public static string DiffMoveLeft = "DiffMoveLeft"; 
    public static string WaterPunch = "WaterPunch";
    public static string CopeletedAnim = "CopeletedAnim";
    public static string DownAnim = "DownAnim";
    public static string UpAnim = "UpAnim";
}

public static class Suffix
{
    public static string Prefab = ".prefab";
    public static string Txt = ".txt";
    public static string Sprite = ".sprite";
}