using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LosePanel : BasePanel<LosePanel>
{
    public Button btnBack;
    public Button btnGoOn;

    void Start()
    {
        btnBack.onClick.AddListener(() =>
        {
            Time.timeScale = 1;
            QuitGame();
        });

        btnGoOn.onClick.AddListener(() =>
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("GameScene");
        });

        HideMe();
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
