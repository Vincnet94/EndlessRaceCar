using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{
    public AudioSource scoreAudio;

    GameManager manager;
    bool addedScore;    //不能反复穿过加分

    void Start()
    {
        manager = GameObject.FindObjectOfType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.transform.root.CompareTag("Player") || addedScore)
        {
            return;
        }

        addedScore = true;

        manager.UpdateScore(1);

        scoreAudio.Play();
    }
}
