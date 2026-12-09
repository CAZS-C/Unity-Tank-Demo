using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel<SettingPanel>
{
    public Slider sliderMusic;
    public Slider sliderSound;

    public Toggle togMusic;
    public Toggle togSound;

    public Button btnClose;

    void Start()
    {
        // 音乐音量变化
        sliderMusic.onValueChanged.AddListener((value) => GameDataMgr.Instance.ChangeBKValue(value));
        // 音效音量变化
        sliderSound.onValueChanged.AddListener((value) => GameDataMgr.Instance.ChangeSoundValue(value));

        // 音乐开关
        togMusic.onValueChanged.AddListener((value) => GameDataMgr.Instance.OpenOrCloseBKMusic(value));
        // 音效开关
        togSound.onValueChanged.AddListener((value) => GameDataMgr.Instance.OpenOrCloseSound(value));

        btnClose.onClick.AddListener(() =>
        {
            HideMe();
            // 设置面板由 GamePanel 打开时会把游戏暂停，关闭时恢复。
            Time.timeScale = 1f;
        });

        HideMe();
    }

    /// <summary>
    /// 每次显示时同步控件状态到当前数据
    /// </summary>
    public void UpdatePanelInfo()
    {
        MusicData data = GameDataMgr.Instance.musicData;

        sliderMusic.value = data.bkValue;
        sliderSound.value = data.soundValue;
        togMusic.isOn = data.isOpenBK;
        togSound.isOn = data.isOpenSound;
    }

    public override void ShowMe()
    {
        base.ShowMe();
        UpdatePanelInfo();
    }
}
