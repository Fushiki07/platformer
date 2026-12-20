using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Boss : MonoBehaviour
{
    [SerializeField] int hp = 3;
    [SerializeField] float baseSpeed = 2.5f;
    [SerializeField] float invulnerableTime = 1.2f;

    Rigidbody2D rb;
    BoxCollider2D col;
    SpriteRenderer sr;
    int maxHp, dir = -1;
    float minX = -9999f, maxX = 9999f, invul;

    public void SetBounds(float min, float max) { minX = min; maxX = max; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        maxHp = hp;
    }

    void Start()
    {
        GameManager.Instance.SetBossHp(hp, maxHp);
    }

    void Update()
    {
        if (invul > 0f)
        {
            invul -= Time.deltaTime;
            sr.enabled = ((int)(Time.time * 20f)) % 2 == 0;
        }
        else sr.enabled = true;
    }

    void FixedUpdate()
    {
        float speed = baseSpeed * (1f + 0.5f * (maxHp - hp));
        float x = transform.position.x;
        if (x <= minX) dir = 1;
        else if (x >= maxX) dir = -1;
        sr.flipX = dir > 0;
        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D c) { Contact(c); }
    void OnCollisionStay2D(Collision2D c) { Contact(c); }

    void Contact(Collision2D c)
    {
        if (!c.collider.CompareTag("Player") || invul > 0f) return;

        bool stomp = c.collider.bounds.min.y > col.bounds.center.y && c.rigidbody.linearVelocity.y <= 0.1f;
        if (!stomp)
        {
            GameManager.Instance.GameOver();
            return;
        }

        c.rigidbody.linearVelocity = new Vector2(c.rigidbody.linearVelocity.x, 14f);
        hp--;
        invul = invulnerableTime;
        Sfx.PlayStomp();
        CameraController.Shake(0.2f, 0.2f);
        Fx.Burst(transform.position, Color.red);
        GameManager.Instance.SetBossHp(hp, maxHp);

        if (hp <= 0)
        {
            Fx.Burst(transform.position, Color.yellow);
            Destroy(gameObject);
            GameManager.Instance.Win();
        }
    }
}