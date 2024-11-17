using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarGameOverTrigger : MonoBehaviour
{
    GameManager manager;

    void Start()
    {
        manager = GameObject.FindObjectOfType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("World piece"))
        {
            manager.GameOver();
        }
    }
}
