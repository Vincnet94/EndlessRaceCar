using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPerlin : MonoBehaviour
{
    private LineRenderer _lineRenderer;
    public float _k = 0.06f; //间隔，平滑度

    public bool UsePerlin;

    // Start is called before the first frame update
    void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        Vector3[] posArr = new Vector3[100];
        float ranX = Random.Range(1, 1000);
        float ranY = Random.Range(1, 1000);

        for (int i = 0; i < 100; i++)
        {
            if (UsePerlin)
            {
                //posArr[i] = new Vector3(i * 0.1f, Mathf.PerlinNoise(i * _k + ranX, i * _k + ranY), 0);
                posArr[i] = new Vector3(i * 0.1f, perlin(i * _k + ranX, i * _k + ranY), 0);
            }
            else
            {
                posArr[i] = new Vector3(i * 0.1f, Random.value, 0);
            }
        }
        _lineRenderer.SetPositions(posArr);
    }

    // 柏林噪声实现原理：二维的线性插值
    public float perlin(float x, float y)
    {
        //声明二维坐标
        Vector2 pos = new Vector2(x, y);

        //声明该点所处的'格子'的四个顶点坐标
        Vector2 rightUp = new Vector2((int)x + 1, (int)y + 1);
        Vector2 rightDown = new Vector2((int)x + 1, (int)y);
        Vector2 leftUp = new Vector2((int)x, (int)y + 1);
        Vector2 leftDown = new Vector2((int)x, (int)y);

        //计算x上的插值
        float v1 = dotGridGradient(leftDown, pos);
        float v2 = dotGridGradient(rightDown, pos);
        float interpolation1 = interpolate(v1, v2, x - (int)x);

        //计算y上的插值
        float v3 = dotGridGradient(leftUp, pos);
        float v4 = dotGridGradient(rightUp, pos);
        float interpolation2 = interpolate(v3, v4, x - (int)x);

        float value = interpolate(interpolation1, interpolation2, y - (int)y);

        return value;
    }

    private float interpolate(float a0, float a1, float w)
    {
        //线性插值
        return a0 + (a1 - a0) * w;
    }

    private float dotGridGradient(Vector2 p1, Vector2 p2)
    {
        Vector2 gradient = randomVector2(p1);
        Vector2 offset = p2 - p1;

        // 点积的值[-1,1]需要映射到灰度值取值[0,1],相当于（Vector2.Dot(gradient, offset) + 1 ）/ 2
        return Vector2.Dot(gradient, offset) / 2 + 0.5f;
    }

    private Vector2 randomVector2(Vector2 p)
    {
        float random = Mathf.Sin(666 + p.x * 5678 + p.y * 1234) * 4321;
        return new Vector2(Mathf.Sin(random), Mathf.Cos(random));
    }
}
