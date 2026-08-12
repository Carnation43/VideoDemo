using UnityEngine;
using System.Collections.Generic;

public class MPBTrick : MonoBehaviour
{
    [Header("每组生成数量与布局")]
    [Tooltip("每一组生成多少个方块")]
    public int cubesPerGroup = 10;

    [Tooltip("同一组内方块的间距")]
    public float spacing = 2f;

    [Tooltip("组与组之间的行间距(Z方向)")]
    public float rowSpacing = 4f;

    [Header("Shader设置")]
    [Tooltip("测试用的基础Shader，留空则自动使用URP Lit")]
    public Shader baseShader;

    [Tooltip("URP Lit的颜色属性名，MPB设置颜色时必须用对属性名才会生效")]
    public string colorPropertyName = "_BaseColor";

    private List<Material> generatedMaterials = new List<Material>();

    void Start()
    {
        Shader shaderToUse = baseShader != null ? baseShader : Shader.Find("Universal Render Pipeline/Lit");

        if (shaderToUse == null)
        {
            Debug.LogError("找不到Shader，请检查项目是否为URP项目，或者手动在Inspector里指定baseShader。");
            return;
        }

        SpawnGroupA_UniqueMaterials(shaderToUse, row: 0);
        SpawnGroupB_SharedMaterialWithMPB(shaderToUse, row: 1);
        SpawnGroupC_SharedMaterialNoChange(shaderToUse, row: 2);

        Debug.Log("MPB兼容性测试场景已生成：A组(独立材质) / B组(共用材质+MPB) / C组(共用材质无改动)，各" + cubesPerGroup + "个。");
    }

    // A组：每个物体独立Material实例，颜色随机
    void SpawnGroupA_UniqueMaterials(Shader shaderToUse, int row)
    {
        Transform root = new GameObject("GroupA_UniqueMaterials").transform;
        root.SetParent(this.transform);

        for (int i = 0; i < cubesPerGroup; i++)
        {
            GameObject cube = CreateCubeAt(i, row, root);

            Material mat = new Material(shaderToUse);
            mat.color = Random.ColorHSV();
            cube.GetComponent<Renderer>().material = mat; // .material会自动生成独立实例
            generatedMaterials.Add(mat);
        }
    }

    // B组：MPB控制
    void SpawnGroupB_SharedMaterialWithMPB(Shader shaderToUse, int row)
    {
        Transform root = new GameObject("GroupB_SharedMaterial_MPB").transform;
        root.SetParent(this.transform);

        Material sharedMat = new Material(shaderToUse);
        sharedMat.color = Color.white;
        generatedMaterials.Add(sharedMat);

        MaterialPropertyBlock mpb = new MaterialPropertyBlock();

        for (int i = 0; i < cubesPerGroup; i++)
        {
            GameObject cube = CreateCubeAt(i, row, root);
            Renderer rend = cube.GetComponent<Renderer>();
            rend.sharedMaterial = sharedMat;

            
            mpb.SetColor(colorPropertyName, Random.ColorHSV());
            rend.SetPropertyBlock(mpb);
        }
    }

    // C组：不改变
    void SpawnGroupC_SharedMaterialNoChange(Shader shaderToUse, int row)
    {
        Transform root = new GameObject("GroupC_SharedMaterial_NoChange").transform;
        root.SetParent(this.transform);

        Material sharedMat = new Material(shaderToUse);
        sharedMat.color = Color.gray;
        generatedMaterials.Add(sharedMat);

        for (int i = 0; i < cubesPerGroup; i++)
        {
            GameObject cube = CreateCubeAt(i, row, root);
            cube.GetComponent<Renderer>().sharedMaterial = sharedMat;
        }
    }

    GameObject CreateCubeAt(int index, int row, Transform parent)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.SetParent(parent);
        cube.transform.position = new Vector3(index * spacing, 0f, row * rowSpacing);
        return cube;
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