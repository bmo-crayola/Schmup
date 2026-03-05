using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 5;
    public bool isEnemyBullet = false;

    void Start()
    {
        if (isEnemyBullet) {
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * speed;
        } else {
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * speed;
        }
        Debug.Log("Wwweeeeee");
    }
}
