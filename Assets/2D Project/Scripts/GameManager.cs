using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public Camera uiCamera;
    public AudioClip backgroundMusic;
    
    private int score = 0;
    private int highScore = 0;
    private static bool hasShownStartUIThisPlaySession = false;
    private const string HIGH_SCORE_KEY = "HIGH_SCORE";

    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.volume = 0.25f;
        audioSource.Play();

        Enemy.OnEnemyDied += EnemyDied;
        EnemyMovement.OnAllEnemiesDied += AllEnemiesDied;
        Player.OnPlayerDied += PlayerDied;

        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);

        highScoreText.text = highScore.ToString("D4");
        scoreText.text = score.ToString("D4");
        if (!hasShownStartUIThisPlaySession) {
            hasShownStartUIThisPlaySession = true;
            StartCoroutine(ShowUI());
        }
        
    }

    void OnDestroy() {
        Enemy.OnEnemyDied -= EnemyDied;
        EnemyMovement.OnAllEnemiesDied -= AllEnemiesDied;
        Player.OnPlayerDied -= PlayerDied;
        audioSource.Stop();
    }

    void EnemyDied(float points) {
        score += (int)points;
        scoreText.text = score.ToString("D4");

        if (score > highScore) {
            highScore = score;
            highScoreText.text = highScore.ToString("D4");

            PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
            PlayerPrefs.Save();
        }
    }

    void AllEnemiesDied() {
        Debug.Log("You Win!");
        audioSource.Stop();
        StartCoroutine(GameOverSequence());
    }

    void PlayerDied() {
        Debug.Log("You Lose!");
        audioSource.Stop();
        StartCoroutine(GameOverSequence());
    }

    IEnumerator GameOverSequence() {
        yield return StartCoroutine(ShowUI());
        ReloadScene();
    }

    IEnumerator ShowUI() {
        Time.timeScale = 0f;

        uiCamera.enabled = true;

        float timer = 0f;
        bool clicked = false;

        while (timer < 3f && !clicked) {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) {
                clicked = true;
            }
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        uiCamera.enabled = false;

        Time.timeScale = 1f;
    }

    void ReloadScene() {
        SceneManager.LoadScene("Tuesday");
    }


}
