using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public Material meshMaterial;

    // 地形相关
    GameObject[] pieces;
    GameObject currentCylinder;
    Vector3[] beginPoints;    //记录每个地形最后横截面的顶点
    public Vector2 dimensions; // 圆柱体的尺寸，x是横截面的顶点数，z是高度的顶点数
    public float scale; // 点与点之间的距离
    public float globalSpeed;   // 地形移动速度，负值表示向后移动
    public int startTransitionLength;   // 用于优化地形之间平滑过渡，值越大，平滑程度越高
    public BasicMovement lampMovement;

    // 柏林噪声相关
    public float perlinScale; // k，k越大，越容易出现尖峰
    public float offset; // b，b越大，越不容易重复
    public float randomness;    // 与b相加，让噪声更多样性
    public float waveHeight; // 越大，越容易出现尖峰

    // 障碍物相关
    public GameObject[] obstacles;
    public int startObstacleChance; // 障碍生成概率，值越大意味着障碍越少，值越小意味着障碍越多
    public GameObject gate;
    public int gateChance;  // 门生成的概率

    // Start is called before the first frame update
    void Start()
    {
        pieces = new GameObject[2];
        beginPoints = new Vector3[(int)dimensions.x + 1];

        for (int i = 0; i < 2; i++)
        {
            GenerateWorldPiece(i);
        }
    }

    void LateUpdate()
    {
        // GameObject是对象引用，在布尔上下文中可以评估为true或false
        // -15f 是为了提前更新地形
        if (pieces[1] && pieces[1].transform.position.z <= -15f)
        {
            StartCoroutine(UpdateWorldPieces());
        }
    }

    IEnumerator UpdateWorldPieces()
    {
        // 选择销毁第一个之后再重新生成，而不是隐藏是为了避免地形重复
        Destroy(pieces[0]);

        pieces[0] = pieces[1];
        pieces[0].name = "World piece _" + 0;

        pieces[1] = CreateCylinder(1);
        pieces[1].transform.position = pieces[0].transform.position + Vector3.forward * (dimensions.y * scale * Mathf.PI);

        UpdateSinglePiece(pieces[1]);

        yield return 0;
    }


    void GenerateWorldPiece(int i)
    {
        // 初始化地形
        pieces[i] = CreateCylinder(i);
        pieces[i].transform.Translate(Vector3.forward * (dimensions.y * scale * Mathf.PI) * i);

        // 让地形移动
        UpdateSinglePiece(pieces[i]);
    }

    void UpdateSinglePiece(GameObject piece)
    {
        // 让地形移动
        BasicMovement movement = piece.AddComponent<BasicMovement>();
        movement.movespeed = -globalSpeed;

        // 让地形旋转
        if (lampMovement != null)
        {
            movement.rotateSpeed = lampMovement.rotateSpeed;
        }

        // 创建结束点，用于判断车走到哪
        GameObject endPoint = new GameObject();
        endPoint.transform.position = piece.transform.position + Vector3.forward * (dimensions.y * scale * Mathf.PI);
        endPoint.transform.parent = piece.transform;
        endPoint.name = "End Point";

        // 改变柏林噪声的b，以确保每个地形都不同于上一个
        offset += randomness;
    }


    public GameObject CreateCylinder(int i)
    {
        // 创建一个新的 GameObject
        GameObject newCylinder = new GameObject();
        newCylinder.name = "World piece _" + i;

        currentCylinder = newCylinder;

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

        // 初始化顶点和uv数据，+1是为了形成顶点闭合
        vertices = new Vector3[(xCount + 1) * (zCount + 1)];
        uvs = new Vector2[(xCount + 1) * (zCount + 1)];

        // 顶点索引
        int index = 0;

        // 横截面的半径计算
        float radius = xCount * scale * 0.5f;

        // 先算出在横截面上的顶点的所有高度顶点
        for (int x = 0; x <= xCount; x++)
        {
            for (int z = 0; z <= zCount; z++)
            {
                // 1.设置顶点和uv数据

                // 获取圆柱体的每个顶点在圆周上所占的角度
                float angle = x * Mathf.PI * 2f / xCount;

                // 通过角度计算出顶点的位置
                // 对于圆柱体，平面需要被包裹成新的形状在顶点上使用余弦和正弦
                vertices[index] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, z * scale * Mathf.PI);

                // 计算uv
                uvs[index] = new Vector2(x * scale, z * scale);

                // 现在，我们可以使用之前的柏林噪声
                float pX = (vertices[index].x * perlinScale) + offset;
                float pZ = (vertices[index].z * perlinScale) + offset;

                // 需要一个中心点和当前的顶点做减法然后归一化，再去计算柏林噪声，实现波动效果
                Vector3 center = new Vector3(0, 0, vertices[index].z);
                vertices[index] += (center - vertices[index]).normalized * Mathf.PerlinNoise(pX, pZ) * waveHeight;


                // 2. 优化地形之间平滑过渡
                if (z < startTransitionLength && beginPoints[0] != Vector3.zero)
                {
                    float perlinPercentage = z * (1f / startTransitionLength);

                    // 构建上一个地形尾部横截面的顶点，因为柏林噪声只影响顶点的x，y，以及前面定义的中心点，所以z值保持原样即可
                    Vector3 beginPoint = new Vector3(beginPoints[x].x, beginPoints[x].y, vertices[index].z);

                    // 插值：B * t + A * ( 1 - t ) ==> A + ( B - A ) * t
                    //vertices[index] = (perlinPercentage * vertices[index]) + ((1f - perlinPercentage) * beginPoint);
                    vertices[index] = beginPoint + (vertices[index] - beginPoint) * perlinPercentage;
                }
                else if (z == zCount)
                {
                    beginPoints[x] = vertices[index];
                }


                // 3. 障碍物生成
                if (UnityEngine.Random.Range(0, startObstacleChance) == 0 && !(gate == null && obstacles.Length == 0))
                {
                    CreateItem(vertices[index], x);
                }


                index++;
            }
        }

        // 初始化三角形数据，一个网格相当于一个矩形，两个三角形，每个三角形有三个顶点，这里用三角形表示是因为图形学的原因，实际是矩形
        triangles = new int[xCount * zCount * 6];

        // for (int startIndex = 0, y = 0, triangleIndex = 0;
        //      startIndex < vertices.Length && y < xCount && triangleIndex < triangles.Length;
        //      startIndex++, y++)
        // {
        //     for (int x = 0; x < zCount; x++, startIndex++, triangleIndex += 6)
        //     {
        //         //当前四边形的第一个三角形 [0, 4, 1], +X ：相当于跳一行
        //         triangles[triangleIndex] = startIndex;
        //         triangles[triangleIndex + 1] = startIndex + zCount + 1;
        //         triangles[triangleIndex + 2] = startIndex + 1;
        //
        //         //当前四边形的第二个三角形 [4, 5, 1]
        //         triangles[triangleIndex + 3] = startIndex + zCount + 1;
        //         triangles[triangleIndex + 4] = startIndex + zCount + 2;
        //         triangles[triangleIndex + 5] = startIndex + 1;
        //     }
        // }
        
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
                x * (zCount + 1) + 1,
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

    void CreateItem(Vector3 vert, int x)
    {
        // 获取当前高度层的中心点
        Vector3 zCenter = new Vector3(0, 0, vert.z);

        // 定义生成障碍物的位置规则
        if (zCenter - vert == Vector3.zero || x == (int)dimensions.x / 4 || x == (int)dimensions.x / 4 * 3)
        {
            return;
        }

        // 实例化障碍物，定义障碍物种类的生成规则
        GameObject newItem = Instantiate(
             (UnityEngine.Random.Range(0, gateChance) == 0) ? gate : obstacles[UnityEngine.Random.Range(0, obstacles.Length)]);
        newItem.transform.rotation = Quaternion.LookRotation(zCenter - vert, Vector3.up);
        newItem.transform.position = vert;
        newItem.transform.SetParent(currentCylinder.transform, false);  // false 表示不改变它的世界坐标
    }

    public Transform GetWorldPiece()
    {
        return pieces[0].transform;
    }
}
