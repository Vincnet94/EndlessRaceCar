using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicMovement : MonoBehaviour
{
    public float movespeed;
    public float rotateSpeed;
    public bool lamp;   // 灯光也挂载这个脚本，灯光选择true，就旋转

    WorldGenerator generator;
    Car car;
    Transform carTransform;

    // Start is called before the first frame update
    void Start()
    {
        generator = GameObject.FindObjectOfType<WorldGenerator>();

        car = GameObject.FindObjectOfType<Car>();
        if (car != null)
        {
            carTransform = car.gameObject.transform;
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (movespeed != 0)
        {
            transform.Translate(Vector3.forward * movespeed * Time.deltaTime);
        }

        if (car != null)
        {
            CheckRotate();
        }
    }

    void CheckRotate()
    {
        Vector3 direction = (lamp) ? Vector3.right : Vector3.forward;

        // 关键
        float carRotation = carTransform.localEulerAngles.y;


        if (carRotation > car.rotationAngle * 2f)
        {
            carRotation = (360 - carRotation) * -1f;
        }

        //rotate this object based on the direction value, speed value, car rotation and world dimensions
        transform.Rotate(direction * -rotateSpeed * (carRotation / (float)car.rotationAngle) * (36f / generator.dimensions.x) * Time.deltaTime);
    }
}
