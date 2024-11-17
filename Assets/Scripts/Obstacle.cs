using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    GameManager manager;

    // Start is called before the first frame update
    void Start()
    {
        manager = GameObject.FindObjectOfType<GameManager>();
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.transform.root.CompareTag("Player"))
        {
            manager.GameOver();
        }
    }
}
