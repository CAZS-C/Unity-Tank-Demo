using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePanel<T> : MonoBehaviour where T:class
{
    private static T instance;
    public static T Instance { get { return instance; } }

    // 面板层级计数器：后打开的显示在上层
    private static int s_panelSortOrder;

    private void Awake()
    {
        instance = this as T;
    }

    public virtual void ShowMe()
    {
        this.gameObject.SetActive(true);
        // 每次打开时递增 Canvas 排序层级，确保最后打开的面板在最前面
        Canvas canvas = GetComponent<Canvas>();
        if (canvas != null)
            canvas.sortingOrder = ++s_panelSortOrder;
    }

    public virtual void HideMe()
    {
        this.gameObject.SetActive(false);
    }
}
