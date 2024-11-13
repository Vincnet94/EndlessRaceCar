using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public Material meshMaterial;
    public Vector2 dimensions; // 圆柱体的尺寸，x是横截面的顶点数，z是高度的顶点数
    public float scale; // 单个顶点的距离缩放系数，影响圆柱体的大小

    // 柏林噪声相关
    public float perlinScale; // k，k越大，越容易出现尖峰
    public float offset; // b，b越大，越不容易重复
    public float waveHeight; // 控制柏林噪声的高度

    public float globalSpeed;

    GameObject[] pieces = new GameObject[2];

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 2; i++)
        {
            GenerateWorldPiece(i);
        }
    }

    void LateUpdate()
    {
        // GameObject是对象引用，在布尔上下文中可以评估为true或false
        if (pieces[1] && pieces[1].transform.position.z <= 0)
        {
            StartCoroutine(UpdateWorldPieces());
        }
    }

    IEnumerator UpdateWorldPieces()
    {
        // 选择销毁第一个之后再生成，而不是隐藏是为了避免地形重复
        Destroy(pieces[0]);

        pieces[0] = pieces[1];
        pieces[1] = CreateCylinder();

        pieces[1].transform.position = pieces[0].transform.position + Vector3.forward * (dimensions.y * scale * Mathf.PI);
        pieces[1].transform.rotation = pieces[0].transform.rotation;

        UpdateSinglePiece(pieces[1]);

        yield return 0;

    }

    void GenerateWorldPiece(int i)
    {
        // 初始化地形
        pieces[i] = CreateCylinder();
        pieces[i].transform.Translate(Vector3.forward * (dimensions.y * scale * Mathf.PI) * i);

        // 
        UpdateSinglePiece(pieces[i]);
    }

    void UpdateSinglePiece(GameObject piece)
    {
        // 地形增加移动
        BasicMovement movement = piece.AddComponent<BasicMovement>();
        movement.movespeed = -globalSpeed;

        // 创建结束点，用于判断车走到哪
        GameObject endPoint = new GameObject();
        endPoint.transform.position = piece.transform.position + Vector3.forward * (dimensions.y * scale * Mathf.PI);
        endPoint.transform.parent = piece.transform;
        endPoint.name = "End Point";
    }


    public GameObject CreateCylinder()
    {
        // 创建一个新的 GameObject
        GameObject newCylinder = new GameObject();
        newCylinder.name = "World piece";

        MeshFilter meshFilter = newCylinder.AddComponent<MeshFilter>();
        meshFilter.mesh = Generate();

        MeshRenderer meshRenderer = newCylinder.AddComponent<MeshRenderer>();
        meshRenderer.material = meshMaterial;

        newCylinder.AddComponent<MeshCollider>();

        return newCylinder;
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

        // 重新计算法线
        mesh.RecalculateNormals();

        return mesh;
    }

    void CreateShape(ref Vector3[] vertices, ref Vector2[] uvs, ref int[] triangles)
    {
        // 向Z轴里面延伸，X是横截面
        int xCount = (int)dimensions.x;
        int zCount = (int)dimensions.y;

        // 初始化顶点和uv数据，+1是为了形成闭合
        vertices = new Vector3[(xCount + 1) * (zCount + 1)];
        uvs = new Vector2[(xCount + 1) * (zCount + 1)];

        int index = 0;

        // 横截面的半径计算
        float radius = xCount * scale * 0.5f;

        // 通过一个双循环，设置顶点和uv数据
        for (int x = 0; x <= xCount; x++)
        {
            // 每个高度层看作是一个横截面
            for (int z = 0; z <= zCount; z++)
            {
                // 获取圆柱体的每个顶点在圆周上所占的角度
                float angle = x * Mathf.PI * 2f / xCount;

                // 通过角度计算出顶点的位置
                vertices[index] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, z * scale * Mathf.PI);

                // 计算uv
                uvs[index] = new Vector2(x * scale, z * scale);

                // 现在，我们可以使用之前的柏林噪声
                float pX = (vertices[index].x * perlinScale) + offset;
                float pZ = (vertices[index].z * perlinScale) + offset;

                // 需要一个中心点和当前的顶点做减法然后归一化，再去计算柏林噪声，实现波动效果
                Vector3 center = new Vector3(0, 0, vertices[index].z);
                vertices[index] += (center - vertices[index]).normalized * Mathf.PerlinNoise(pX, pZ) * waveHeight;

                index++;
            }
        }

        // 初始化三角形数据，一个网格相当于一个矩形，两个三角形，每个三角形有三个顶点，这里用三角形表示是因为图形学的原因，实际是矩形
        triangles = new int[xCount * zCount * 6];

        // 创建一个数组，存网格中6个三角形顶点，方便调用
        int[] boxBase = new int[6];
        int current = 0;

        for (int x = 0; x < xCount; x++)
        {
            boxBase = new int[]
            {
                // A
                x * (zCount + 1),
                x * (zCount + 1) + 1,
                (x + 1) * (zCount + 1),
                // B
                x * (zCount + 1)
                    + 1,
                (x + 1) * (zCount + 1) + 1,
                (x + 1) * (zCount + 1),
            };

            for (int z = 0; z < zCount; z++)
            {
                // 计算下一个正方形的顶点索引
                for (int i = 0; i < 6; i++)
                {
                    boxBase[i] = boxBase[i] + 1;
                }

                // 把这6个顶点填充到具体的三角形中
                for (int j = 0; j < 6; j++)
                {
                    // 由于在设置三角形时，当前的 boxBase 数组已经包含了移动后的值（即加1后的值），
                    // 但在三角形的定义中，应该使用的是之前的顶点索引，因此这里减去1
                    // 这种索引管理是在构造网格时，保证顶点之间连接正确的一种常见做法。
                    triangles[current + j] = boxBase[j] - 1;
                }

                current += 6;
            }
        }
    }

    public Transform GetWorldPiece()
    {
        return pieces[0].transform;
    }
}
