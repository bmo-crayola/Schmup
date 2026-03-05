using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public delegate void EnemyDiedFunc(float points);
    public static event EnemyDiedFunc OnEnemyDied;
    public float points = 10f;

    public GameObject bulletPrefab;

    void Start()
    {
        StartCoroutine(ShootLoop());
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Ouch!");
        
        // todo - destroy the bullet
        if (collision.gameObject.layer == LayerMask.NameToLayer("Bullet")) {
            Destroy(collision.gameObject);
            Destroy(gameObject);

            OnEnemyDied?.Invoke(points);
        }

        // todo - trigger death animation
    }

    IEnumerator ShootLoop() {
        while (true) {
            float wait = Random.Range(5f, 50f);
            yield return new WaitForSeconds(wait);

            Vector3 spawnPos = transform.position + new Vector3(0f, -0.25f, 0f);
            GameObject shot = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

            Destroy(shot, 3f);
        }
    }

}
