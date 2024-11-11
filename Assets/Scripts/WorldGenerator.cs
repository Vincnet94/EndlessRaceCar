using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public Material meshMaterial;

    // Start is called before the first frame update
    void Start()
    {
        CreateCylinder();
    }

    public void CreateCylinder()
    {
        // 创建一个新的 GameObject
        GameObject newCylinder = new GameObject();
        newCylinder.name = "World piece";

        MeshFilter meshFilter = newCylinder.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = newCylinder.AddComponent<MeshRenderer>();

        meshRenderer.material = meshMaterial;
        meshFilter.mesh = Generate();

        newCylinder.AddComponent<MeshCollider>();

    }

    Mesh Generate()
    {
        // 创建一个新的 Mesh
        Mesh mesh = new Mesh();
        mesh.name = " MESH";

        // 需要uv，顶点，三角形数据
        Vector3[] vertices = null;
        Vector2[] uvs = null;
        int[] triangles = null;

        // 创建形状
        CreateShape(ref vertices, ref uvs, ref triangles);

        // 给mesh赋值
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;

        return mesh;
    }

    void CreateShape(ref Vector3[] vertices, ref Vector2[] uvs, ref int[] triangles)
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
