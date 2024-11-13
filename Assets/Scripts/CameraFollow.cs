using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform camTarget;

    public float height = 5.0f;
    public float distance = 6.0f;
    public float rotationDamping = 1.0f;
    public float heightDamping = 0.5f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void LateUpdate()
    {
        if (camTarget == null)
        {
            return;
        }

        float wantedRotationAngle = camTarget.eulerAngles.y;   // 所需的旋转角度
        float wantedHeight = camTarget.position.y + height;    // 所需的高度
        float currentRotationAngle = transform.eulerAngles.y;   // 当前的旋转角度
        float currentHeight = transform.position.y;     // 当前的高度

        currentRotationAngle = Mathf.LerpAngle(currentRotationAngle, wantedRotationAngle, rotationDamping * Time.deltaTime);
        currentHeight = Mathf.Lerp(currentHeight, wantedHeight, heightDamping * Time.deltaTime);

        Quaternion currentRotation = Quaternion.Euler(0, currentRotationAngle, 0);

        // 
        transform.position = camTarget.position;
        transform.position -= currentRotation * Vector3.forward * distance;

        // 
        transform.position = new Vector3(transform.position.x, currentHeight, transform.position.z);

        transform.LookAt(camTarget);
    }
}
