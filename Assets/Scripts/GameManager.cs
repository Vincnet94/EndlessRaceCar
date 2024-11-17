using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text scoreLabel;
    public Text timeLabel;
    public Text gameOverScoreLabel;
    public Text gameOverBestLabel;

    public Animator UIAnimator;
    public Animator gameOverAnimator;
    public AudioSource gameOverAudio;
    public Car car;

    float time;
    int score;
    bool gameOver;

    // Start is called before the first frame update
    void Start()
    {
        UpdateScore(0);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTimer();

        if (gameOver && (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
        {
            UIAnimator.SetTrigger("Start");
            StartCoroutine(LoadScene(SceneManager.GetActiveScene().name));
        }
    }

    void UpdateTimer()
    {
        time += Time.deltaTime;

        int timer = (int)time;
        int seconds = timer % 60;
        int minutes = timer / 60;

        string secondsRounded = ((seconds < 10) ? "0" : "") + seconds;
        string minutesRounded = ((minutes < 10) ? "0" : "") + minutes;

        timeLabel.text = minutesRounded + ":" + secondsRounded;
    }

    public void UpdateScore(int points)
    {
        score += points;
        scoreLabel.text = "" + score;
    }

    public void GameOver()
    {
        if (gameOver)
        {
            return;
        }

        SetScore();

        gameOverAnimator.SetTrigger("Game over");
        gameOverAudio.Play();

        // 实现车子被撞坏的效果
        car.FallApart();

        gameOver = true;

        foreach (BasicMovement basicMovement in GameObject.FindObjectsOfType<BasicMovement>())
        {
            basicMovement.movespeed = 0;
            basicMovement.rotateSpeed = 0;
        }
    }

    void SetScore()
    {
        if (score > PlayerPrefs.GetInt("best"))
        {
            PlayerPrefs.SetInt("best", score);
        }

        gameOverScoreLabel.text = "score: " + score;
        gameOverBestLabel.text = "best: " + PlayerPrefs.GetInt("best");
    }

    IEnumerator LoadScene(string scene)
    {
        yield return new WaitForSeconds(0.6f);

        SceneManager.LoadScene(scene);
    }
}
