using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[ExecuteAlways]
public class Quad : MonoBehaviour
{
    public Material material;
    public Vector3[] vertices =
    {
        new Vector3(-0.5f, -0.5f, 0.5f),    // v0
        new Vector3(0.5f, -0.5f, 0.5f),     // v1
        new Vector3(-0.5f, -0.5f, -0.5f),   // v2
        new Vector3(0.5f, -0.5f, -0.5f),    // v3
        new Vector3(-0.5f, 0.5f, 0.5f),     // v4
        new Vector3(0.5f, 0.5f, 0.5f),      // v5
        new Vector3(-0.5f, 0.5f, -0.5f),    // v6
        new Vector3(0.5f, 0.5f, -0.5f),     // v7
    };
    public Vector3[] Normals =
    {
        new Vector3(0f, 0f, 1f),    // v4, v5, v0, v1
        new Vector3(0f, 0f, -1f),   // v7, v6, v3, v2
        new Vector3(0f, 1f, 0f),    // v6, v7, v4, v5
        new Vector3(0f, -1f, 0f),   // v0, v1, v2, v3
        new Vector3(-1f, 0f, 0f),   // v6, v4, v2, v0
        new Vector3(1f, 0f, 0f),    // v5, v7, v1, v3
    };

    private List<Mesh> quadMeshes = new List<Mesh>();

    [Header("Create Quad Function")]
    public int[] triangles = new int[]
    {
        0, 2, 1,
        1, 2, 3
    };
    public Vector2[] uv = new Vector2[]
    {
        new Vector2(1f, 1f),
        new Vector2(0f, 1f),
        new Vector2(1f, 0f),
        new Vector2(0f, 0f),
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        render();
    }

    void Update()
    {
        transform.Rotate(Vector3.up, 30f * Time.deltaTime);
        transform.Rotate(Vector3.left, 30f * Time.deltaTime);
    }
    public void render()
    {
        quadMeshes.Clear();
        CreateQuad(new Vector3[] { vertices[4], vertices[5], vertices[0], vertices[1] }, Normals[0]);
        CreateQuad(new Vector3[] { vertices[7], vertices[6], vertices[3], vertices[2] }, Normals[1]);
        CreateQuad(new Vector3[] { vertices[6], vertices[7], vertices[4], vertices[5] }, Normals[2]);
        CreateQuad(new Vector3[] { vertices[0], vertices[1], vertices[2], vertices[3] }, Normals[3]);
        CreateQuad(new Vector3[] { vertices[6], vertices[4], vertices[2], vertices[0] }, Normals[4]);
        CreateQuad(new Vector3[] { vertices[5], vertices[7], vertices[1], vertices[3] }, Normals[5]);

        CombineQuads();
    }

    public void test()
    {
        // No Update() ou num botão:
        Vector3[] verts = GetComponent<MeshFilter>().mesh.vertices;
        verts[0] = verts[0] + Vector3.up * 0.1f;
        GetComponent<MeshFilter>().mesh.vertices = verts;
    }

    void CreateQuad(Vector3[] faceVertices, Vector3 normal)
    {
        Mesh mesh = new Mesh();

        mesh.vertices = faceVertices;

        mesh.triangles = triangles;

        mesh.normals = new Vector3[]
        {
            normal,
            normal,
            normal,
            normal
        };

        mesh.uv = uv;

        quadMeshes.Add(mesh);
    }

    void CombineQuads()
    {
        CombineInstance[] combine = new CombineInstance[quadMeshes.Count];
        for (int i = 0; i < quadMeshes.Count; i++)
        {
            combine[i].mesh = quadMeshes[i];
            combine[i].transform = Matrix4x4.identity;
        }
        
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null)
            mf = gameObject.AddComponent<MeshFilter>();

        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr == null)
            mr = gameObject.AddComponent<MeshRenderer>();

        Mesh combinedMesh = new Mesh();
        combinedMesh.CombineMeshes(combine);
        mf.sharedMesh = combinedMesh;
        mr.sharedMaterial = material;
    }
}
