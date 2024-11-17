using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public AudioSource scoreAudio;
    public Animator UIAnimator;
    public Image imgMute;

    bool isPlay = true;

    void Start()
    {
        imgMute.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()))
        {
            if (!(Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began &&
                 EventSystem.current.IsPointerOverGameObject((Input.GetTouch(0).fingerId))))
            {
                StartGame();
            }
        }
    }

    public void StartGame()
    {
        UIAnimator.SetTrigger("Start");
        StartCoroutine(LoadScene("Game"));
    }

    IEnumerator LoadScene(string scene)
    {
        yield return new WaitForSeconds(0.6f);

        SceneManager.LoadScene(scene);
    }

    public void Mute()
    {
        if (scoreAudio && isPlay)
        {
            scoreAudio.Pause();
            imgMute.enabled = true;
            isPlay = false;
        }
        else
        {
            scoreAudio.Play();
            imgMute.enabled = false;
            isPlay = true;
        }
    }
}
