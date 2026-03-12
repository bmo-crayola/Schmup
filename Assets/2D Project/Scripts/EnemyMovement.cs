using UnityEngine;
using System.Collections;

public class EnemyMovement : MonoBehaviour
{
    public float moveDelay = 0.5f;
    public float moveAmount = 0.5f;
    public float leftEdge = -0.5f;
    public float rightEdge = 4.5f;

    public delegate void AllEnemiesDiedFunc();
    public static event AllEnemiesDiedFunc OnAllEnemiesDied;
    public delegate void EnemyStepFunc();
    public static event EnemyStepFunc OnEnemyStep;

    private bool movingRight = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Move());
        Enemy.OnEnemyDied += EnemyDied;
    }

    void OnDestroy() {
        Enemy.OnEnemyDied -= EnemyDied;
    }

    IEnumerator Move() {
        while (true) {
            yield return new WaitForSeconds(moveDelay);

            if (transform.position.x > rightEdge) {
                movingRight = false;
                transform.position += Vector3.down * moveAmount;
            } else if (transform.position.x < leftEdge) {
                movingRight = true;
                transform.position += Vector3.down * moveAmount;
            }

            if (movingRight) {
                transform.position += Vector3.right * moveAmount;
            } else {
                transform.position += Vector3.left * moveAmount;
            }

            OnEnemyStep?.Invoke();
        }
    }

    void EnemyDied(float points) {
        moveDelay = Mathf.Max(0.1f, moveDelay - 0.01f);
        StartCoroutine(DelayFrameBeforeCheck());
    }

    IEnumerator DelayFrameBeforeCheck() {
        yield return null;
        CheckAllEnemiesDead();
    }

    void CheckAllEnemiesDead() {
        Enemy[] enemies = GetComponentsInChildren<Enemy>(true);

        if (enemies.Length == 0) {
            OnAllEnemiesDied?.Invoke();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
