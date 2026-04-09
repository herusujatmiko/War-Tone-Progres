using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        transform.Translate(
            Vector2.right
            * speed
            * Time.deltaTime
        );
    }

    void OnCollisionEnter2D(
        Collision2D collision)
    {
        if (collision.gameObject
            .CompareTag("Enemy"))
         {
            Vector2 direction =
                (
                    collision.transform.position
                    - transform.position
                ).normalized;

            Enemy enemy =
                collision.gameObject
                .GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(1);
                enemy.Knockback(direction);
            }

            Destroy(gameObject);
        }
    }
}