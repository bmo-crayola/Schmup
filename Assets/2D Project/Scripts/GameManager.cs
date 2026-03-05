using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public Camera uiCamera;
    
    private int score = 0;
    private int highScore = 0;
    private static bool hasShownStartUIThisPlaySession = false;
    private const string HIGH_SCORE_KEY = "HIGH_SCORE";

    void Start()
    {
        // todo - sign up for notification about enemy death 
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
        StartCoroutine(GameOverSequence());
    }

    void PlayerDied() {
        Debug.Log("You Lose!");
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
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }


}
