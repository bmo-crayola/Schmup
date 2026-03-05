using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootOffsetTransform;

    public delegate void PlayerDiedFunc();
    public static event PlayerDiedFunc OnPlayerDied;

    void Start()
    {
        // todo - get and cache animator
    }
    
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            GameObject shot = Instantiate(bulletPrefab, shootOffsetTransform.position, Quaternion.identity);
            Debug.Log("Bang!");

            // todo - destroy the bullet after 3 seconds
            Destroy(shot, 3f);
            // todo - trigger shoot animation
            GetComponent<Animator>().SetTrigger("Shot Trigger");
        } else if (Keyboard.current != null && Keyboard.current.aKey.isPressed) {
            transform.position += Vector3.left * Time.deltaTime * 5f;
        } else if (Keyboard.current != null && Keyboard.current.dKey.isPressed) {
            transform.position += Vector3.right * Time.deltaTime * 5f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.layer == LayerMask.NameToLayer("EnemyBullets")) {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            OnPlayerDied?.Invoke();
        }
    }
}
