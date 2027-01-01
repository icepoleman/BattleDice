using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    private const string RESOLUTION_KEY = "Resolution";
    private const string SCREEN_MODE_KEY = "ScreenMode";
    private const string TEXT_SPEED_KEY = "TextSpeed";

    private readonly (int width, int height)[] resolutions16_9 = new[]
    {
        (1280, 720),
        (1366, 768),
        (1600, 900),
        (1920, 1080),
        (2560, 1440)
    };

    private readonly float[] textSpeedValues = { 0.1f, 0.05f, 0.01f };

    [SerializeField] Button btn_newGame;
    [SerializeField] Button btn_continue;
    [SerializeField] Button btn_setting;
    [SerializeField] Button btn_creator;
    [SerializeField] Button btn_exitGame;
    [SerializeField] Button btn_all_H_Scene;
    [Header("開發人員名單")]
    [SerializeField] creatorPanelPopup creatorPanelPopup;
    [Header("表演用")]
    [SerializeField] Animator anim_menu;
    void Awake()
    {
        SaveManager.LoadGlobalUnlock();
        LoadSavedSettingsIfHasSave();
        AddressableManager.PreloadAssetAsync<GameObject>(ABconfig.COMMON_PREFABS + "SaveLoadPanel" + ".prefab");
        AddressableManager.PreloadAssetAsync<GameObject>(ABconfig.COMMON_PREFABS + "SetPanel" + ".prefab");
        AtlasLoader.Instance.Init();
    }
    private void Start()
    {
        GameDataManager.OnCgRoom = false;
        SteamAchievementManager.Instance.UnlockAchievement("TEST_001");//test
        btn_newGame.onClick.AddListener(OnNewGameClicked);
        btn_exitGame.onClick.AddListener(() =>
        {
            Application.Quit();
        });
        btn_continue.onClick.AddListener(async () =>
        {
            GameObject loadPanel = await UIManager.ShowCommonPanel("SaveLoadPanel");
            loadPanel.GetComponent<SaveLoadPanel>().SetUp(SaveLoadPanel.PanelType.Load);
        });
        btn_setting.onClick.AddListener(async () =>
        {
            await UIManager.ShowCommonPanel("SetPanel");
        });
        btn_creator.onClick.AddListener(() =>
        {
            creatorPanelPopup.OpenPanel();
        });
        btn_all_H_Scene.onClick.AddListener(() =>
        {
            EventCenter.Dispatch(StateEvent.EVENT_ENTER_CG_ROOM);
        });
        btn_continue.interactable = SaveManager.HasAnySave();

        // TEST
        BuffDatabase.LoadFromCSV();

        AudioManager.Instance.PlayBGM("Bgm_Menu");
        SceneLoader.HideLoadingScreen();
    }
    private void LoadSavedSettingsIfHasSave()
    {
        if (GameDataManager.isFirstOpen)
        {
            GameDataManager.isFirstOpen = false;
            return; // 已經是第一次開啟遊戲，不需要再次調整解析度
        }
        bool hasSave = SaveManager.HasAnySave();

        if (!hasSave)
        {
            EnsureWindowedIfNoResolutionSave();
            return;
        }

        ApplySavedScreenMode();
        ApplySavedResolution();
        ApplySavedTextSpeed();

        // AudioManager 初始化時會自行載入音量/靜音設定，這裡只確保初始化已完成。
        _ = AudioManager.Instance;
    }

    private void EnsureWindowedIfNoResolutionSave()
    {
        if (!PlayerPrefs.HasKey(RESOLUTION_KEY) && !PlayerPrefs.HasKey(SCREEN_MODE_KEY))
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
            PlayerPrefs.Save();
        }
    }

    private void ApplySavedScreenMode()
    {
        if (!PlayerPrefs.HasKey(SCREEN_MODE_KEY))
        {
            return;
        }

        int savedMode = Mathf.Clamp(PlayerPrefs.GetInt(SCREEN_MODE_KEY, 2), 0, 2);
        switch (savedMode)
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case 1:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
            default:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }
    }

    private void ApplySavedResolution()
    {
        int savedIndex = PlayerPrefs.GetInt(RESOLUTION_KEY, -1);
        if (savedIndex < 0 || savedIndex >= resolutions16_9.Length)
        {
            return;
        }

        var res = resolutions16_9[savedIndex];
        Screen.SetResolution(res.width, res.height, Screen.fullScreenMode);
    }

    private void ApplySavedTextSpeed()
    {
        int savedIndex = Mathf.Clamp(PlayerPrefs.GetInt(TEXT_SPEED_KEY, 1), 0, textSpeedValues.Length - 1);
        ChatWindow.TypingSpeed = textSpeedValues[savedIndex];
    }

    async void OnNewGameClicked()
    {
        anim_menu.Play("fadeOut");
        AudioManager.Instance.PlaySFX("Sound_Click1");
        //等一秒
        await Task.Delay(1500);
        //Todo 加入載入存檔
        GameDataManager.PreparationRoomStage = "1-1";//初始整備室
        GameDataManager.CurrentMap = 0;
        GameDataManager.TriggeredStageStories.Clear();
        GameDataManager.CurrentStage = "1-1";
        GameDataManager.tmpClearMapStageMark.Add(GameDataManager.GetMapStageMark("1-1"));//初始整備室
        GameDataManager.PlayerData.currentBlood = 100;
        GameDataManager.PlayerData.maxBlood = 100;
        GameDataManager.Gold = 0;
        GameDataManager.RecycleCount = 0;
        GameDataManager.Gear = 0;
        GameDataManager.PlayerData.keepDiceCount = 1;
        GameDataManager.PlayerData.skillIDs = new List<int>() { 1, 5 }; //預設技能
        GameDataManager.HasSkillIDs = new HashSet<int> { 1, 5 }; //預設擁有技能ID
        GameDataManager.PlayerData.diceCount = 3;
        GameDataManager.PlayerData.maxRollCount = 1;
        GameDataManager.charactersAffinity = new int[] { 0, 0, 0, 0 };//角色親密度歸零
        GameDataManager.SocialPoint = 0;//社交點數歸零
        GameDataManager.unlockedAffinityStages.Clear();//解鎖的親密度關卡
        GameDataManager.viewed_H_Stories.Clear();//清空本存檔看過的 H 劇情
        GameDataManager.BackUpKey = 1;

        await UIManager.ShowCommonPanel("ChangeNamePanel");
    }
}
