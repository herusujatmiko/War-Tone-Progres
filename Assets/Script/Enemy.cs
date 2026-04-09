using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 3;

    public float knockbackForce = 5f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

    public void Knockback(Vector2 direction)
    {
        rb.linearVelocity =
            direction * knockbackForce;
    }
}