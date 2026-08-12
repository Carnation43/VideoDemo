using UnityEngine;

public class CubeSwarmManager : MonoBehaviour
{
    [Header("生成设置")]
    public GameObject cubePrefab; // 挂载默认Cube预制体
    public int spawnCount = 1000; // 生成数量
    public float spawnRadius = 20f; // 生成范围

    [Header("移动设置")]
    public float moveSpeed = 5f; // 移动速度

    private Transform[] cubeTransforms;
    private Vector3[] moveDirections;

    void Start()
    {
        cubeTransforms = new Transform[spawnCount];
        moveDirections = new Vector3[spawnCount];

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 randomPos = Random.insideUnitSphere * spawnRadius;
            GameObject cube = Instantiate(cubePrefab, randomPos, Quaternion.identity);

            cubeTransforms[i] = cube.transform;

            moveDirections[i] = Random.onUnitSphere;
        }
    }

    void Update()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 nextPos = cubeTransforms[i].position += moveDirections[i] * moveSpeed * Time.deltaTime;

            if (nextPos.magnitude > spawnRadius)
            {
                Vector3 normal = nextPos.normalized;
                moveDirections[i] = Vector3.Reflect(moveDirections[i], normal);
                nextPos = cubeTransforms[i].position + moveDirections[i] * moveSpeed * Time.deltaTime;
            }

            cubeTransforms[i].position = nextPos;
        }
    }
}