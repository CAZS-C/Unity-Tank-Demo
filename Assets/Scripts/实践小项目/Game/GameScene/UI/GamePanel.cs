using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : BasePanel<GamePanel>
{
    public Button btnQuit;
    public Button btnSetting;
    // Slider 作为延迟缩减的底色条（interactable=false，仅用于显示）
    public Slider sliderHP;
    // 红条覆盖在 Slider 上方，立即缩减
    public Image imgRedHP;

    private Coroutine m_hpCoroutine;
    private Coroutine m_widthCoroutine;

    // 血条宽度动态变化
    private int m_baseMaxHP;      // 玩家默认血量上限
    private float m_baseBarWidth;  // 血条默认像素宽度

    void Start()
    {
        m_baseBarWidth = sliderHP.GetComponent<RectTransform>().sizeDelta.x;

        btnSetting.onClick.AddListener(() =>
        {
            // 打开设置时暂停游戏，避免玩家在调音量时被敌人攻击。
            Time.timeScale = 0f;
            SettingPanel.Instance.ShowMe();
        });

        btnQuit.onClick.AddListener(() =>
        {
            // 退出确认面板同样需要暂停，隐藏面板时由 QuitPanel 恢复时间缩放。
            Time.timeScale = 0f;
            QuitPanel.Instance.ShowMe();
        });
    }

    /// <summary>
    /// 注册玩家默认血量上限（PlayerObj.Start 中调用）
    /// </summary>
    public void Init(int defaultMaxHP)
    {
        m_baseMaxHP = defaultMaxHP;
    }

    /// <summary>
    /// 更新血条：红条立即缩减，底色条延迟追赶。血量上限变化时血条宽度做增长缓动。
    /// </summary>
    public void UpdateHP(int maxHP, int HP)
    {
        float ratio = (float)HP / maxHP;

        // 红条立即响应
        imgRedHP.fillAmount = ratio;

        // 底色条平滑追赶
        if (m_hpCoroutine != null)
            StopCoroutine(m_hpCoroutine);
        m_hpCoroutine = StartCoroutine(SmoothHPBar(ratio));

        // 血量上限变化 → 血条宽度缓动
        if (m_baseMaxHP > 0 && m_baseBarWidth > 0 && maxHP != m_baseMaxHP)
        {
            float targetWidth = m_baseBarWidth * ((float)maxHP / m_baseMaxHP);
            if (m_widthCoroutine != null)
                StopCoroutine(m_widthCoroutine);
            m_widthCoroutine = StartCoroutine(SmoothBarWidth(targetWidth));
        }
    }

    private IEnumerator SmoothHPBar(float target)
    {
        while (Mathf.Abs(sliderHP.value - target) > 0.002f)
        {
            sliderHP.value = Mathf.Lerp(sliderHP.value, target, Time.unscaledDeltaTime * 4f);
            yield return null;
        }
        sliderHP.value = target;
    }

    private IEnumerator SmoothBarWidth(float target)
    {
        RectTransform rt = sliderHP.GetComponent<RectTransform>();
        float start = rt.sizeDelta.x;
        float elapsed = 0f;
        float duration = 0.4f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            rt.sizeDelta = new Vector2(Mathf.Lerp(start, target, t), rt.sizeDelta.y);
            yield return null;
        }
        rt.sizeDelta = new Vector2(target, rt.sizeDelta.y);
    }
}
