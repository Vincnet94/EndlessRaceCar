using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    public Transform[] wheelMeshes;
    public WheelCollider[] wheelColliders;

    public int rotateSpeed;
    public int rotationAngle;
    public int wheelRotateSpeed;

    public Transform[] grassEffects;
    public Transform[] skidMarkPivots;
    public GameObject skidMark;
    public float skidMarkDelay;
    public float skidMarkSize;

    int targetRotation;
    WorldGenerator generator;

    // Start is called before the first frame update
    void Start()
    {
        generator = GameObject.FindObjectOfType<WorldGenerator>();
        StartCoroutine(SkidMark());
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


    IEnumerator SkidMark()
    {
        while (true)
        {
            //wait for the delay in between individual skid marks
            yield return new WaitForSeconds(skidMarkDelay);


            for (int i = 0; i < skidMarkPivots.Length; i++)
            {
                GameObject newskidMark = Instantiate(skidMark, skidMarkPivots[i].position, skidMarkPivots[i].rotation);
                newskidMark.transform.parent = generator.GetWorldPiece();
                newskidMark.transform.localScale = new Vector3(1, 1, 4) * skidMarkSize;
            }

        }
    }
}
