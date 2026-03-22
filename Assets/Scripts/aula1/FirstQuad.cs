using UnityEngine;

public class FirstQuad : MonoBehaviour
{

    public Material material;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = {
            new Vector3(-0.5f, 0.5f, 0f), // 0: top-left
            new Vector3( 0.5f, 0.5f, 0f), // 1: top-right
            new Vector3(-0.5f, -0.5f, 0f), // 2: bottom-left
            new Vector3( 0.5f, -0.5f, 0f), // 3: bottom-right
        };

        int[] triangles = {
            0, 1, 2,
            1, 3, 2
        };

        Vector3[] normals = {
            Vector3.back,
            Vector3.back,
            Vector3.back,
            Vector3.back,
        };

        Vector2[] uv = {
            new Vector2(0f, 1f), // vertex 0 → canto sup-esq da textura
            new Vector2(1f, 1f), // vertex 1 → canto sup-dir
            new Vector2(0f, 0f), // vertex 2 → canto inf-esq
            new Vector2(1f, 0f), // vertex 3 → canto inf-dir
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.normals = normals;
        mesh.uv = uv;

        gameObject.AddComponent<MeshFilter>().mesh = mesh;
        gameObject.AddComponent<MeshRenderer>();

        gameObject.GetComponent<MeshRenderer>().material =  material;

    }

    // Update is called once per frame
    void Update()
    {

    }
}
