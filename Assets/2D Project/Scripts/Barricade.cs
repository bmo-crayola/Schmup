using UnityEngine;

public class Barricade : MonoBehaviour
{
    public int health = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Bullet") || collision.gameObject.layer == LayerMask.NameToLayer("EnemyBullets")) {
            health -= 1;
            Destroy(collision.gameObject);

            if (health <= 0) {
                Destroy(gameObject);
            } else {
                transform.localScale *= 0.825f;
            }
        }
    }
}
