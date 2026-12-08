using System.Collections;
using System.Collections.Generic;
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
            SceneManager.LoadScene("BeginScene");
        });

        btnGoOn.onClick.AddListener(() =>
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("GameScene");
        });

        HideMe();
    }
}
