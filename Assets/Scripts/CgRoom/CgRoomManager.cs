using UnityEngine;
using UnityEngine.UI;

public class CgRoomManager : MonoBehaviour
{
    [SerializeField] private Button btn_back;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameDataManager.OnCgRoom = true;
        GameDataManager.PlayerName = "阿祥";
        SceneLoader.HideLoadingScreen();
        AudioManager.Instance.PlayBGM("Bgm_CgRoom", true, 1.0f);
        btn_back.onClick.AddListener(() =>
        {
            GameDataManager.OnCgRoom = false;
            btn_back.interactable = false;
            EventCenter.Dispatch(StateEvent.EVENT_ENTER_MENU);
        });
    }
}
