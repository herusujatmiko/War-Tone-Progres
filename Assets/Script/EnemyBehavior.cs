using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public float speed = 2f;
    public int damage = 1;
    public float attackCooldown = 1f;
    public Transform pointA;
    public Transform pointB;

    private Transform player;
    private bool isChasing = false;

    private Rigidbody2D rb;
    private float lastAttackTime;
    private Transform targetPoint;

    void Start()
    {
        targetPoint = pointA;
        rb = GetComponent<Rigidbody2D>();

        player = GameObject
            .FindGameObjectWithTag("Player")
            .transform;

    }

    void Update()
    {
        if (isChasing)
        {
            ChasePlayer();
        }
        if (!isChasing)
{
    Patrol();
}
        float distance =
        Vector2.Distance(
        transform.position,
        player.position
        
    );

if (distance < 1.5f)
{
    Attack();
}
    }

    void ChasePlayer()
    {
        Vector2 direction =
            (player.position - transform.position)
            .normalized;

        rb.linearVelocity = new Vector2(
            direction.x * speed,
            rb.linearVelocity.y
        );
    }
    void Attack()
{
    if (Time.time >= lastAttackTime)
    {
        player
            .GetComponent<PlayerHealth>()
            .TakeDamage(damage);

        lastAttackTime =
            Time.time + attackCooldown;
    }
}
void Patrol()
{
    transform.position = Vector2.MoveTowards(
        transform.position,
        targetPoint.position,
        speed * Time.deltaTime
    );

    if (Vector2.Distance(
        transform.position,
        targetPoint.position) < 0.2f)
    {
        if (targetPoint == pointA)
            targetPoint = pointB;
        else
            targetPoint = pointA;
    }
}

    private void OnTriggerEnter2D(
        Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isChasing = true;
        }
    }

    private void OnTriggerExit2D(
        Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isChasing = false;
        }
    }
}