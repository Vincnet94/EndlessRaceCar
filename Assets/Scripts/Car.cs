using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    public Rigidbody rb;

    public Transform[] wheelMeshes;
    public WheelCollider[] wheelColliders;
    public GameObject ragdoll;      // 被撞坏的小车对象

    public int rotateSpeed;
    public int rotationAngle;
    public float minRotationDifference; // 车子最小旋转阈值
    public int wheelRotateSpeed;

    // 特效相关
    public Transform[] grassEffects;    // 车轮烟尘特效
    public Transform[] skidMarkPivots;  // 滑痕生成点
    public GameObject skidMark;     // 滑痕预制体
    public float skidMarkDelay;     // 生成滑痕的时间间隔
    public float skidMarkSize;
    public float grassEffectOffset;

    // 模拟物理相关 
    public Transform back;          // 施加力的位置
    public float constantBackForce;     // 车子后方额外向下力

    int targetRotation;
    WorldGenerator generator;
    bool skidMarkRoutine;   // 是否显示滑痕
    float lastRotation;     // 上一次车子的旋转角度

    // Start is called before the first frame update
    void Start()
    {
        generator = GameObject.FindObjectOfType<WorldGenerator>();
        StartCoroutine(SkidMark());
    }

    void FixedUpdate()
    {
        UpdateEffects();
    }

    // 一般的物理，用LateUpdate控制方向
    void LateUpdate()
    {
        // 让车轮不断保持旋转
        for (int i = 0; i < wheelMeshes.Length; i++)
        {
            //set the wheel mesh to the position of the wheel collider
            Quaternion quat;
            Vector3 pos;

            wheelColliders[i].GetWorldPose(out pos, out quat);

            wheelMeshes[i].position = pos;

            //rotate the wheel so it looks like we're driving
            wheelMeshes[i].Rotate(Vector3.right * Time.deltaTime * wheelRotateSpeed);
        }

        if (Input.GetMouseButton(0) || Input.GetAxis("Horizontal") != 0)
        {
            UpdateTargetRotation();
        }
        else if (targetRotation != 0)
        {
            //else, rotate back to the center
            targetRotation = 0;
        }

        Vector3 rotation = new Vector3(transform.localEulerAngles.x, targetRotation, transform.localEulerAngles.z);
        // Quaternion.Euler ：欧拉角转四元数
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(rotation), rotateSpeed * Time.deltaTime);
    }

    // 更新车的旋转角度
    void UpdateTargetRotation()
    {
        //如果没有按方向键或a/d键
        if (Input.GetAxis("Horizontal") == 0)
        {
            //get the mouse position (left/right side of the screen)
            if (Input.mousePosition.x > Screen.width * 0.5f)
            {
                //rotate right
                targetRotation = rotationAngle;
            }
            else
            {
                //rotate left
                targetRotation = -rotationAngle;
            }
        }
        else
        {
            //如果按方向键或a/d键，则根据水平输入值旋转汽车
            targetRotation = (int)(rotationAngle * Input.GetAxis("Horizontal"));
        }
    }

    void UpdateEffects()
    {
        // 轮子在地面上不加额外向下力，不在就加上额外向下力
        bool addForce = true;

        // 检查从上一帧开始是否旋转了小车
        bool rotated = Mathf.Abs(lastRotation - transform.localEulerAngles.y) > minRotationDifference;

        for (int i = 0; i < 2; i++)
        {
            // 获取后面两个车轮
            Transform wheelMesh = wheelMeshes[i + 2];

            // 检查车轮是否在地面上
            if (Physics.Raycast(wheelMesh.position, Vector3.down, grassEffectOffset * 1.5f))
            {
                // 车轮烟尘特效如果没显示，让它显示
                if (!grassEffects[i].gameObject.activeSelf)
                {
                    grassEffects[i].gameObject.SetActive(true);
                }

                // 更新车轮烟尘特效的位置和高度
                float effectHeight = wheelMesh.position.y - grassEffectOffset;
                Vector3 targetPosition = new Vector3(grassEffects[i].position.x, effectHeight, wheelMesh.position.z);
                grassEffects[i].position = targetPosition;

                // 更新滑痕的位置
                skidMarkPivots[i].position = targetPosition;

                addForce = false;
            }
            else if (grassEffects[i].gameObject.activeSelf)
            {
                // 如果车轮不在地面上并且车轮烟尘特效显示，就隐藏车轮烟尘特效
                grassEffects[i].gameObject.SetActive(false);
            }
        }

        // 车轮不在地面上，就加上额外向下力
        if (addForce)
        {
            rb.AddForceAtPosition(back.position, Vector3.down * constantBackForce);
            skidMarkRoutine = false;
        }
        else
        {
            if (targetRotation != 0)
            {
                if (rotated && skidMarkRoutine == false)
                {
                    skidMarkRoutine = true;
                }
                else if (!rotated && skidMarkRoutine == true)
                {
                    skidMarkRoutine = false;
                }
            }
            else
            {
                // 直走时，滑痕不显示
                skidMarkRoutine = false;
            }
        }

        // 记录上一次的旋转角度
        lastRotation = transform.localEulerAngles.y;
    }


    public void FallApart()
    {
        Instantiate(ragdoll, transform.position, transform.rotation);
        gameObject.SetActive(false);
    }

    IEnumerator SkidMark()
    {
        while (true)
        {
            yield return new WaitForSeconds(skidMarkDelay);

            if (skidMarkRoutine)
            {
                for (int i = 0; i < skidMarkPivots.Length; i++)
                {
                    GameObject newskidMark = Instantiate(skidMark, skidMarkPivots[i].position, skidMarkPivots[i].rotation);
                    newskidMark.transform.parent = generator.GetWorldPiece();
                    newskidMark.transform.localScale = new Vector3(1, 1, 4) * skidMarkSize;
                }
            }
        }
    }
}
