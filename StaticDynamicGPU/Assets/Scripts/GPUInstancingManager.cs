using UnityEngine;

public class GPUInstancingManager : MonoBehaviour
{
    [Header("渲染资源")]
    public Mesh instanceMesh;
    public Material instanceMaterial;

    [Header("生成设置")]
    public int instanceCount = 10000;
    public float spawnRadius = 20f;
    public float moveSpeed = 5f;

    private Matrix4x4[][] batches;
    private Vector3[] positions;
    private Vector3[] dir;
    private int batchCount;

    private float sqrSpawnRadius;

    void Start()
    {
        sqrSpawnRadius = spawnRadius * spawnRadius;

        batchCount = (instanceCount + 1022) / 1023;

        batches = new Matrix4x4[batchCount][];
        positions = new Vector3[instanceCount];
        dir = new Vector3[instanceCount];

        for (int i = 0; i < instanceCount; i++)
        {
            positions[i] = Random.insideUnitSphere * spawnRadius;
            dir[i] = Random.onUnitSphere;
        }

        int count = 0;
        for (int i = 0; i < batchCount; i++)
        {
            int size = Mathf.Min(1023, instanceCount - count);
            batches[i] = new Matrix4x4[size];
            count += size;
        }
    }

    void Update()
    {
        int globalIndex = 0;
        float dt = Time.deltaTime;

        for (int i = 0; i < batchCount; i++)
        {
            Matrix4x4[] batch = batches[i];
            for (int j = 0; j < batch.Length; j++)
            {
                Vector3 pos = positions[globalIndex];
                Vector3 currentDir = dir[globalIndex];

                pos += currentDir * moveSpeed * dt;

                if (pos.sqrMagnitude > sqrSpawnRadius)
                {
                    Vector3 normal = pos.normalized;

                    pos = normal * spawnRadius;

                    currentDir = Vector3.Reflect(currentDir, normal);
                    dir[globalIndex] = currentDir;
                }

                positions[globalIndex] = pos;

                batch[j] = Matrix4x4.TRS(pos, Quaternion.identity, Vector3.one);

                globalIndex++;
            }

            Graphics.DrawMeshInstanced(instanceMesh, 0, instanceMaterial, batch);
        }
    }
}