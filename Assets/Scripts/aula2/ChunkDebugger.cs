using UnityEngine;
public class ChunkDebugger : MonoBehaviour
{
    [SerializeField] private Material chunkMaterial;
    [SerializeField, Min(1)] private int area = 1;
    [SerializeField, Min(1)] private int height = 1; // chunk columns tall

    [SerializeField, Range(1, 64)] private int chunkSize = 16;

    [SerializeField, Range(-1, 1)] public float densityThreshold = -0.3f;

    [SerializeField, Range(0, 1)] public float scale = 0.05f;
    [SerializeField, Range(0, 10)] public int octaves = 4;

    [SerializeField, Range(-10000, 10000)] public int noiseOffsetX = 0;
    [SerializeField, Range(-10000, 10000)] public int noiseOffsetY = 0;
    [SerializeField, Range(-10000, 10000)] public int noiseOffsetZ = 0;

    [SerializeField, Range(0, 16)] public int stoneHeight = 2;
    int noiseOffsetX_random = 0;
    int noiseOffsetY_random = 0;
    int noiseOffsetZ_random = 0;
    [SerializeField, Range(0, 1)] public float offsetScale = 1;

    public bool randomizeSeed = false;
    [Min(0)] public int seed = 42;

    void Start()
    {
        GenerateChunks();
    }

    void GenRandom()
    {
        noiseOffsetX_random = Random.Range(-10000, 10000);
        noiseOffsetY_random = Random.Range(-10000, 10000);
        noiseOffsetZ_random = Random.Range(-10000, 10000);
    }

    public void GenerateChunks()
    {
        ClearChunks();

        Random.InitState(seed);
        GenRandom();

        for (float x = -area/2f; x < area/2f; x++)
        for (float z = -area/2f; z < area/2f; z++)
        for (int y = 0; y < height; y++)
        {
            createChunk(new Vector3(x * chunkSize, y * chunkSize, z * chunkSize));
        }
    }

    public void ClearChunks()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    void createChunk(Vector3 pos)
    {
        GameObject go = new GameObject("Chunk_" + pos.x + "_" + pos.y + "_" + pos.z);
        go.transform.SetParent(transform);
        go.transform.position = pos;

        Chunk chunk = go.AddComponent<Chunk>();
        chunk.chunkMaterial = chunkMaterial;
        chunk.chunkSize = chunkSize;
        chunk.densityThreshold = densityThreshold;
        chunk.scale = scale;
        chunk.octaves = octaves;
        chunk.noiseOffsetX = noiseOffsetX + noiseOffsetX_random;
        chunk.noiseOffsetY = noiseOffsetY + noiseOffsetY_random;
        chunk.noiseOffsetZ = noiseOffsetZ + noiseOffsetZ_random;
        chunk.stoneHeight = stoneHeight;
        chunk.offsetScale = offsetScale;
        //chunk.Generate();
    }
}