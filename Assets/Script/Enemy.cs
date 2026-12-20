using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float flipCooldown = 0.4f;

    Rigidbody2D rb;
    BoxCollider2D col;
    SpriteRenderer sr;
    int dir = -1;
    float lastFlip;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        Destroy(gameObject, 120f);
        sr.flipX = dir > 0;
    }

    void FixedUpdate()
    {
        Bounds b = col.bounds;

        bool grounded = Physics2D.OverlapBox(
            new Vector2(b.center.x, b.min.y - 0.05f),
            new Vector2(b.size.x * 0.8f, 0.1f), 0f, groundLayer);

        if (grounded && Time.time - lastFlip > flipCooldown)
        {
            float frontX = b.center.x + dir * (b.extents.x + 0.05f);
            bool wall = Physics2D.Raycast(new Vector2(frontX, b.center.y), Vector2.right * dir, 0.1f, groundLayer);
            bool ground = Physics2D.Raycast(new Vector2(frontX, b.min.y + 0.05f), Vector2.down, 0.4f, groundLayer);

            if (wall || !ground)
            {
                dir = -dir;
                sr.flipX = dir > 0;
                lastFlip = Time.time;
            }
        }

        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (!c.collider.CompareTag("Player")) return;

        bool stomp = c.collider.bounds.min.y > col.bounds.center.y && c.rigidbody.linearVelocity.y <= 0.1f;
        if (stomp)
        {
            c.rigidbody.linearVelocity = new Vector2(c.rigidbody.linearVelocity.x, 12f);
            Sfx.PlayStomp(); 
            Fx.Burst(transform.position, Color.white);
            GameManager.Instance.AddCoins(3);
            CameraController.Shake(0.1f, 0.1f);
            Destroy(gameObject);
        }
        else
        {
            GameManager.Instance.GameOver();
        }
    }
}