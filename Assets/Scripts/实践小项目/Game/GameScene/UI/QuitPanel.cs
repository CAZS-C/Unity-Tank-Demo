using UnityEngine;
using UnityEngine.UI;

public class QuitPanel : BasePanel<QuitPanel>
{
    public Button btnQuit;
    public Button btnGoOn;
    public Button btnClose;

    void Start()
    {
        btnQuit.onClick.AddListener(() =>
        {
            QuitGame();
        });

        btnGoOn.onClick.AddListener(() =>
        {
            HideMe();
        });

        btnClose.onClick.AddListener(() =>
        {
            HideMe();
        });

        HideMe();
    }

    public override void HideMe()
    {
        base.HideMe();
        Time.timeScale = 1;
    }

    /// <summary>
    /// 退出游戏；编辑器内停止 Play，方便直接验证按钮行为。
    /// </summary>
    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
