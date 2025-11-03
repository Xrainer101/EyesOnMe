using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject deathScreen;
    public Image deathScreenImage;

    public GameObject gameOverScreen;
    public TMP_Text deathQuote;
    public string[] deathQuotes;

    public static event Action OnReset;
    public static bool GameIsRunning;

    public float timeRemaining;
    public TMP_Text timeText;
    public static event Action OnWin;

    public GameObject whiteScreen;
    public Image whiteScreenImage;

    public GameObject winScreen;

    public GameObject holyAmbience;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FeatherMeter.OnPlayerDied += GameOverScreen;
        StartGame();
    }

    void StartGame()
    {
        gameOverScreen.SetActive(false);
        deathScreen.SetActive(false);
        deathScreenImage.CrossFadeAlpha(0.5f, 0f, true);
        winScreen.SetActive(false);
        whiteScreen.SetActive(false);
        whiteScreenImage.CrossFadeAlpha(0f, 0f, true);
        holyAmbience.SetActive(true);
        Time.timeScale = 1;
        GameIsRunning = true;
        timeRemaining = 120f;
        MusicManager.PlayBackgroundMusic(false);
    }

    void GameOverScreen()
    {
        SoundEffectManager.Play("Death");
        holyAmbience.SetActive(false);
        MusicManager.PauseBackgroundMusic();
        StartCoroutine(GameOver());
    }

    public void ResetGame()
    {
        StartGame();
        OnReset.Invoke();
    }

    IEnumerator GameOver()
    {
        //Debug.Log("Pausing...");
        GameIsRunning = false;
        deathScreen.SetActive(true);
        yield return new WaitForSeconds(1f);
        deathScreenImage.CrossFadeAlpha(1f, 0.5f, true);
        yield return new WaitForSeconds(0.5f);
        deathQuote.text = deathQuotes[UnityEngine.Random.Range(0, deathQuotes.Length)];
        gameOverScreen.SetActive(true);
        deathScreenImage.CrossFadeAlpha(0f, 1f, true);
        yield return new WaitForSeconds(1f);
        deathScreen.SetActive(false);
        Time.timeScale = 0;
        //Debug.Log("Resuming...");
    }

    // Update is called once per frame
    void Update()
    {
        if (timeRemaining > 0 && GameIsRunning) {
            timeRemaining -= Time.deltaTime;
            timeText.text = Mathf.FloorToInt(timeRemaining + 1).ToString();
        } else
        {
            timeRemaining = 0;
            if (GameIsRunning)
            {
                OnWin.Invoke();
                MusicManager.PauseBackgroundMusic();
                holyAmbience.SetActive(false);
                SoundEffectManager.Play("Win");
                StartCoroutine(Win());
            }
        }
    }

    IEnumerator Win()
    {
        GameIsRunning = false;
        whiteScreen.SetActive(true);
        whiteScreenImage.CrossFadeAlpha(1f, 1f, true);
        yield return new WaitForSeconds(1f);
        winScreen.SetActive(true);
        yield return new WaitForSeconds(1f);
        whiteScreenImage.CrossFadeAlpha(0f, 1f, true);
        yield return new WaitForSeconds(1f);
        whiteScreen.SetActive(false);
        Time.timeScale = 0;
    }
}
