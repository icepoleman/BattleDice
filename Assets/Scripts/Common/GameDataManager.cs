
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
//遊戲資料管理器
public static class GameDataManager
{
    public static string language = "tw";    // 語言設定 (預設為繁體中文)
    public static bool TestMode = false; // 測試模式開關
    public static bool OnCgRoom = false; // 是否在CG房間
    public static string PlayerName = "阿祥";
    public static PlayerData PlayerData { get; set; } = new PlayerData();    // 玩家資料
    public static HashSet<int> HasSkillIDs { get; set; } = new HashSet<int>();    // 擁有的技能ID
    public static int CurrentMap { get; set; } = 1;    // 當前地圖
    public static HashSet<string> tmpClearMapStageMark { get; set; } = new HashSet<string>();//紀錄當前完成關卡標記
    public static HashSet<string> ClearMapStageMark { get; set; } = new HashSet<string>();//紀錄當前完成關卡
    public static HashSet<string> ALLClearMapStageMark { get; set; } = new HashSet<string>();//總計錄
    public static HashSet<string> TriggeredStageStories { get; } = new HashSet<string>();

    public static string GetMapStageMark(string stageId)
    {
        return $"Map{CurrentMap}:{stageId}";
    }

    public static void RecordMapStage(string stageId)
    {
        tmpClearMapStageMark.Add(GetMapStageMark(stageId));
    }

    public static void CommitSavePointStageRecords()
    {
        foreach (string mark in tmpClearMapStageMark)
        {
            ClearMapStageMark.Add(mark);
        }
    }

    public static void CompleteCurrentMapStageRecords()
    {
        foreach (string mark in ClearMapStageMark)
        {
            ALLClearMapStageMark.Add(mark);
        }
        foreach (string mark in tmpClearMapStageMark)
        {
            ALLClearMapStageMark.Add(mark);
        }
        ClearMapStageMark.Clear();
        tmpClearMapStageMark.Clear();
    }

    public static float MapScrollValue { get; set; } = 0f; // 地圖滾動位置
    public static String EndMap { get; set; } = "Map3-2";    // 結束地圖 完成後進入結局
    public const int RecycleMaxCount = 8;
    private static int recycleCount;
    public static int RecycleCount
    {
        get => recycleCount;
        set => recycleCount = Math.Max(0, Math.Min(value, RecycleMaxCount));
    }
    private static string _currentStage;
    public static string CurrentStage
    {
        get => _currentStage;
        set
        {
            LastCurrentStage = _currentStage;
            _currentStage = value;
        }
    }

    public static string LastCurrentStage { get; private set; }    // 上一次的關卡資料
    public static string PreparationRoomStage { get; set; } = "PreparationRoom"; //打輸回到的準備室關卡
    public static int Gold { get; set; } = 0;          // 當前金幣數量
    public static int Gear { get; set; } = 0;    // 當前齒輪數量(強化素材)
    public static int BackUpKey { get; set; } = 0;
    public static int TmpEnemyID { get; set; } = 0;
    public static string TmpAvgChapter { get; set; } = "Chapter1";
    public static string TmpCompletedStory { get; set; } = "";//打贏劇情(用於打完怪物後) 使用後清空
    //遊戲進度
    public static HashSet<string> unlocked_H_Stages { get; set; } = new HashSet<string>();//已解鎖 H 關卡ID
    public static HashSet<string> viewed_H_Stories { get; set; } = new HashSet<string>();//每個存檔看過的 H 劇情ID
    public static Dictionary<string, string[]> H_Stages_Affinity { get; set; } = new Dictionary<string, string[]>
    {
        { "JailerGirl", new string[] { "H_JailerGirl_0","H_JailerGirl_1" } },
        { "Witch", new string[] { "H_Witch_1","H_Witch_2" } },
        { "WolfGirl", new string[] { "H_WolfGirl_1","H_WolfGirl_2" } },
        { "Idol", new string[] { "H_Idol_1" } },
        { "Warden", new string[] { } }
    };/*   {
        { "JailerGirl", new string[] { "H_JailerGirl_0","H_JailerGirl_1","H_JailerGirl_2" } },
        { "Witch", new string[] { "H_Witch_1","H_Witch_2" } },
        { "WolfGirl", new string[] { "H_WolfGirl_1","H_WolfGirl_2" } },
        { "Idol", new string[] { "H_Idol_1","H_Idol_2" } },
        { "Warden", new string[] { "H_Warden_1","H_Warden_2" } }
    };*/
    public static int SocialPoint { get; set; } = 0;//社交點數 用於解鎖好感度關卡
    public static bool inPreparationRoom { get; set; } = false;//是否在整備室
    public static HashSet<string> unlockedAffinityStages { get; set; } = new HashSet<string>();//已解鎖親密度關卡ID
    public static int[] charactersAffinity = { 0, 0, 0, 0 };//角色親密度
    public static int SafeRoomLevel { get; set; } = 0;//整備室等級，0 女獄卒 1 女巫 2 狼少女 3 偶像
    public static Dictionary<string, int> supChargeList = new Dictionary<string, int>();//支援者充能紀錄
    public static string[] SupList = { "Witch", "WolfGirl", "Idol" }; //支援者列表

    public static bool DreamMode { get; set; } = false;//回看模式
    public static bool isFirstOpen = true; //避免回大廳重複調整解析度
    public static bool isFirstOpenTreasureBox = true;
    public static bool isFirstOpenDiceGame = true;
    public static bool showCompleteStory = false; //是否顯示完成劇情

    public static List<MapInfoData> AllMapInfo { get; set; } = new List<MapInfoData>();

    public static MapInfoData GetNowMapInfo()
    {
        return AllMapInfo[CurrentMap];
    }
    //提升好感度
    public static async void AddAffinity(string role, int affinityIncrease)
    {
        if (DreamMode)
        {
            Console.WriteLine($"回看模式不增加好感度");
            return; // 回看模式不增加好感度
        }
        // 根據 stageId 決定增加哪個角色的親密度
        switch (role)
        {
            case "JailerGirl":
                charactersAffinity[0] += affinityIncrease;
                break;
            case "Witch":
                charactersAffinity[1] += affinityIncrease;
                break;
            case "WolfGirl":
                charactersAffinity[2] += affinityIncrease;
                break;
            case "Idol":
                charactersAffinity[3] += affinityIncrease;
                break;
            default:
                Console.WriteLine($"未知的角色ID: {role}");
                break;
        }
        EventCenter.Dispatch(StateEvent.EVENT_SHOW_HINT_BUBBLE, LanguageManager.GetFormat("T_AffinityIncrease", affinityIncrease));
    }

    public static int GetRoleAffinity(string role)
    {
        switch (role)
        {
            case "JailerGirl":
                return charactersAffinity[0];
            case "Witch":
                return charactersAffinity[1];
            case "WolfGirl":
                return charactersAffinity[2];
            case "Idol":
                return charactersAffinity[3];
            default:
                Console.WriteLine($"未知的角色ID: {role}");
                return -1;
        }
    }
    public static int GetRoleAffinityLevel(string role)
    {
        int affinity = GetRoleAffinity(role);
        if (affinity < 0)
        {
            return -1;
        }

        return Math.Min(affinity / 100, 5);
    }

    //記錄解鎖好感度關卡 H關卡共用
    public static void UnlockAffinityStage(string stageId)
    {
        Console.WriteLine($"嘗試解鎖好感度關卡: {stageId}");
        if (stageId.StartsWith("Affinity_"))
        {
            unlockedAffinityStages.Add(stageId);
            Console.WriteLine($"解鎖好感度關卡: {stageId}");
        }
        if (stageId.StartsWith("H_"))
        {
            if (unlocked_H_Stages.Add(stageId)) // 只有新增成功才儲存
            {
                Console.WriteLine($"解鎖 H 關卡: {stageId}");
                SaveManager.SaveGlobalUnlock(); // 自動儲存全域解鎖資料
            }
        }

    }

    public static void RecordViewedHStory(string storyId)
    {
        if (!string.IsNullOrEmpty(storyId) && storyId.StartsWith("H_"))
        {
            viewed_H_Stories.Add(storyId);
        }
    }

    // 升級等級存儲
    private static Dictionary<PowerUpType, int> powerUpLevels = new Dictionary<PowerUpType, int>()
    {
        { PowerUpType.MaxBlood, 0 },
        { PowerUpType.DiceCount, 0 },
        { PowerUpType.KeepDiceCount, 0 },
        { PowerUpType.MaxRollCount, 0 }
    };

    /// <summary>
    /// 取得升級等級
    /// </summary>
    public static int GetPowerUpLevel(PowerUpType type)
    {
        return powerUpLevels.TryGetValue(type, out int level) ? level : 0;
    }

    /// <summary>
    /// 設定升級等級
    /// </summary>
    public static void SetPowerUpLevel(PowerUpType type, int level)
    {
        powerUpLevels[type] = level;
    }
    public static void AddSkill(int skillID)
    {
        if (!HasSkillIDs.Contains(skillID))
        {
            HasSkillIDs.Add(skillID);
            if (PlayerData.skillIDs.Count < 4 && !PlayerData.skillIDs.Contains(skillID))//技能沒滿會自動加入
            {
                List<int> skillIDs = new List<int>(PlayerData.skillIDs) { skillID };
                PlayerData.skillIDs = skillIDs;
            }
            SaveManager.AutoSave();
            EventCenter.Dispatch(StateEvent.EVENT_SHOW_HINT_BUBBLE, $"獲得新技能: {SkillDatabase.GetSkillConfig(skillID).skillName}");
        }
    }
}
public enum RoleType
{
    JailerGirl,
    Witch,
    WolfGirl,
    Idol,
    Warden
}