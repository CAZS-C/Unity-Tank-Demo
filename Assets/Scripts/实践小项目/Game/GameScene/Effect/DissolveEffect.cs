using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 坦克死亡溶解效果：挂载到需要溶解效果的GameObject上。
/// 调用 StartDissolve() 后，脚本会：
///   1. 收集所有子对象的 MeshRenderer
///   2. 为每个材质创建 dissolve shader 实例（独立溶解，不互扰）
///   3. 禁用 Collider、Rigidbody、坦克脚本
///   4. 启动协程，在 duration 秒内将 _DissolveAmount 从 0 驱动到 1
///   5. 协程结束后 Destroy(gameObject)
/// </summary>
public class DissolveEffect : MonoBehaviour
{
    [Header("Dissolve Settings")]
    public float duration = 3f;
    public Color edgeColor = new Color(1f, 0.3f, 0f, 1f);
    public float edgeWidth = 0.05f;
    public float noiseStrength = 0.08f;

    [Header("Shader Reference")]
    public Shader dissolveShader;

    // 运行时创建的材质实例列表（OnDestroy 时统一清理）
    private List<Material> dissolveMaterials = new List<Material>();
    private bool isDissolving;

    // Shader 预热：首次创建材质实例触发 GPU 编译并缓存，避免首个敌人溶解时显示回退 Shader（蓝色）
    private static bool s_shaderPreWarmed;
    private Material m_preWarmMat;

    void Awake()
    {
        if (!s_shaderPreWarmed && dissolveShader != null)
        {
            // 创建临时材质触发 Shader 编译，保留到 Start() 确保至少存活一帧
            m_preWarmMat = new Material(dissolveShader);
            m_preWarmMat.hideFlags = HideFlags.HideAndDontSave;
            s_shaderPreWarmed = true;
        }
    }

    void Start()
    {
        if (m_preWarmMat != null)
        {
            Destroy(m_preWarmMat);
            m_preWarmMat = null;
        }
    }

    /// <summary>
    /// 启动溶解动画。重复调用无效。
    /// </summary>
    public void StartDissolve()
    {
        if (isDissolving) return;
        isDissolving = true;

        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length == 0 || dissolveShader == null)
        {
            // 兜底：没有 renderer 或没有 Shader 则直接销毁
            Destroy(gameObject);
            return;
        }

        // ---- 计算整体包围盒 ----
        Bounds combinedBounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            combinedBounds.Encapsulate(renderers[i].bounds);

        float objBottom = combinedBounds.min.y;
        float objTop = combinedBounds.max.y;
        float height = objTop - objBottom;
        if (height < 0.0001f) height = 1f;

        // ---- 为每个 Renderer 上的每个材质创建溶解实例 ----
        foreach (MeshRenderer renderer in renderers)
        {
            Material[] mats = renderer.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                Material newMat = new Material(dissolveShader);

                // 拷贝原始贴图/颜色属性（兼容 Standard 和 BlendColorsOverlayTexture 两种 shader）
                CopyIfExists(mats[i], newMat, "_Color1");
                CopyIfExists(mats[i], newMat, "_Color2");
                CopyTextureIfExists(mats[i], newMat, "_MainTex");
                CopyTextureIfExists(mats[i], newMat, "_MaskTex");
                CopyFloatIfExists(mats[i], newMat, "_Glossiness");
                CopyFloatIfExists(mats[i], newMat, "_Metallic");
                CopyIfExists(mats[i], newMat, "_Color");

                // 设置溶解参数
                newMat.SetFloat("_ObjBottom", objBottom);
                newMat.SetFloat("_ObjTop", objTop);
                newMat.SetColor("_EdgeColor", edgeColor);
                newMat.SetFloat("_EdgeWidth", edgeWidth);
                newMat.SetFloat("_NoiseStrength", noiseStrength);
                newMat.SetFloat("_DissolveAmount", 0f);

                dissolveMaterials.Add(newMat);
                mats[i] = newMat;
            }
            renderer.materials = mats;
        }

        // ---- 禁用游戏逻辑组件 ----
        DisableGameplayComponents();

        // ---- 启动溶解协程（使用 unscaledDeltaTime） ----
        StartCoroutine(DissolveCoroutine());
    }

    /// <summary>
    /// 禁用碰撞体、刚体、坦克脚本，确保死亡后不再参与游戏逻辑
    /// </summary>
    private void DisableGameplayComponents()
    {
        // 禁用所有碰撞体
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
            col.enabled = false;

        // 禁用 Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        // 禁用所有 TankBaseObj 子类（MonsterObject, MonsterTower 等）
        TankBaseObj tank = GetComponent<TankBaseObj>();
        if (tank != null)
            tank.enabled = false;
    }

    /// <summary>
    /// 溶解协程：每帧更新所有材质实例的 _DissolveAmount，使用 unscaledDeltaTime
    /// 以确保 timeScale=0 时动画也能正常播放
    /// </summary>
    private IEnumerator DissolveCoroutine()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float amount = Mathf.Clamp01(elapsed / duration);

            foreach (Material mat in dissolveMaterials)
            {
                if (mat != null)
                    mat.SetFloat("_DissolveAmount", amount);
            }

            yield return null;
        }

        // 确保最终状态精确为 1
        foreach (Material mat in dissolveMaterials)
        {
            if (mat != null)
                mat.SetFloat("_DissolveAmount", 1f);
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        // 清理运行时创建的材质实例，避免内存泄漏
        foreach (Material mat in dissolveMaterials)
        {
            if (mat != null)
                Destroy(mat);
        }
        dissolveMaterials.Clear();
    }

    // ---- 辅助：安全地从原材质拷贝属性到新材质 ----
    private static void CopyIfExists(Material src, Material dst, string propertyName)
    {
        if (src.HasProperty(propertyName))
            dst.SetColor(propertyName, src.GetColor(propertyName));
    }

    private static void CopyTextureIfExists(Material src, Material dst, string propertyName)
    {
        if (src.HasProperty(propertyName))
        {
            Texture tex = src.GetTexture(propertyName);
            if (tex != null)
                dst.SetTexture(propertyName, tex);
        }
    }

    private static void CopyFloatIfExists(Material src, Material dst, string propertyName)
    {
        if (src.HasProperty(propertyName))
            dst.SetFloat(propertyName, src.GetFloat(propertyName));
    }
}
