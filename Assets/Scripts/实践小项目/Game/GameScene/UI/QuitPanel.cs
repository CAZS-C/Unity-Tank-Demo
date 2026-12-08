using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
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
            SceneManager.LoadScene("BeginScene");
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
}
