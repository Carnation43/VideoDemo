using UnityEngine;
using System.Collections.Generic;
using Unity.Profiling;

public class SRPBatcherTestSetup : MonoBehaviour
{
    [Header("生成数量与布局")]
    public int cubeCount = 150;

    [Tooltip("每行摆放多少个，用于控制阵列形状")]
    public int columns = 15;

    [Tooltip("方块之间的间距")]
    public float spacing = 2f;

    [Header("材质设置")]
    [Tooltip("测试用的基础Shader，留空则自动使用URP Lit")]
    public Shader baseShader;
    public Material baseMaterial;

    [Tooltip("勾选后每个方块使用独立材质实例(不同颜色)，用于制造SetPass差异；不勾选则全部共用同一份材质")]
    public bool useUniqueMaterials = true;

    [Header("测试环境控制")]
    [Tooltip("关闭垂直同步")]
    public bool disableVSync = true;
    public bool showOnScreenStats = true;
    [Tooltip("GUI文字刷新间隔")]
    public float statsRefreshInterval = 0.3f;

    private List<Material> generatedMaterials = new List<Material>();

    // Profiler内置计数器：渲染线程耗时 & SetPass Calls数量
    private ProfilerRecorder renderThreadRecorder;
    private ProfilerRecorder setPassCallsRecorder;

    private float refreshTimer;
    private int frameCountSinceRefresh;
    private float timeSinceRefresh;
    private string displayText = "统计数据准备中...";

    void Awake()
    {
        if (disableVSync)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1; 
        }
    }

    void OnEnable()
    {
        renderThreadRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Render Thread Frame Time");
        setPassCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
    }

    void OnDisable()
    {
        renderThreadRecorder.Dispose();
        setPassCallsRecorder.Dispose();
    }

    void Start()
    {
        SpawnTestObjects();
    }

    void Update()
    {
        frameCountSinceRefresh++;
        timeSinceRefresh += Time.unscaledDeltaTime;
        refreshTimer += Time.unscaledDeltaTime;

        if (refreshTimer >= statsRefreshInterval)
        {
            float avgFps = timeSinceRefresh > 0f ? frameCountSinceRefresh / timeSinceRefresh : 0f;

            // 转成毫秒
            double renderThreadNs = renderThreadRecorder.Valid ? renderThreadRecorder.LastValue : 0;
            double renderThreadMs = renderThreadNs * 1e-6;

            long setPassCalls = setPassCallsRecorder.Valid ? setPassCallsRecorder.LastValue : 0;

            displayText = $"FPS: {avgFps:0.0}\n" +
                           $"渲染线程耗时: {renderThreadMs:0.00} ms\n" +
                           $"SetPass Calls: {setPassCalls}\n" +
                           $"方块数: {cubeCount}\n" +
                           $"独立材质: {(useUniqueMaterials ? "是" : "否")}";

            refreshTimer = 0f;
            frameCountSinceRefresh = 0;
            timeSinceRefresh = 0f;
        }
    }

    void SpawnTestObjects()
    {
        Shader shaderToUse = baseShader != null ? baseShader : Shader.Find("Universal Render Pipeline/Lit");

        if (shaderToUse == null)
        {
            Debug.LogError("找不到Shader，请检查项目是否为URP项目，或者手动在Inspector里指定baseShader。");
            return;
        }

        // 如果不使用独立材质，先建一份共用材质
        Material sharedMat = null;
        if (!useUniqueMaterials)
        {
            sharedMat = new Material(shaderToUse);
            sharedMat = baseMaterial;
        }

        Transform root = new GameObject("SRPBatcherTest_Cubes").transform;
        root.SetParent(this.transform);

        for (int i = 0; i < cubeCount; i++)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.SetParent(root);

            float x = (i % columns) * spacing;
            float z = (i / columns) * spacing;
            cube.transform.position = new Vector3(x, 0f, z);

            Renderer rend = cube.GetComponent<Renderer>();

            if (useUniqueMaterials)
            {
                // 每个方块独立材质实例，颜色随机——用来验证SRP Batcher
                // 即使材质参数不同，只要Shader一致依然能合批
                Material mat = new Material(shaderToUse);
                mat.color = Random.ColorHSV();
                rend.material = mat; // 用.material而非.sharedMaterial，自动生成独立实例
                generatedMaterials.Add(mat);
            }
            else
            {
                rend.sharedMaterial = sharedMat;
            }
        }

        Debug.Log($"SRP Batcher测试场景已生成：{cubeCount}个方块，独立材质：{useUniqueMaterials}");
    }

    void OnGUI()
    {
        if (!showOnScreenStats) return;

        GUIStyle style = new GUIStyle();
        style.fontSize = 28;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, 450, 160), displayText, style);
    }

    void OnDestroy()
    {
        // 清理
        foreach (var mat in generatedMaterials)
        {
            if (mat != null) Destroy(mat);
        }
    }
}