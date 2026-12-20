using UnityEngine;

public class Flyer : MonoBehaviour
{
    [SerializeField] float amplitude = 1.5f;
    [SerializeField] float speed = 2f;
    [SerializeField] float sway = 1f;

    Vector3 start;
    float phase;
    BoxCollider2D col;

    void Start()
    {
        start = transform.position;
        phase = Random.value * 6.28f;
        col = GetComponent<BoxCollider2D>();
        Destroy(gameObject, 120f);
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speed * 0.5f + phase) * sway;
        float y = Mathf.Sin(Time.time * speed + phase) * amplitude;
        transform.position = start + new Vector3(x, y, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Rigidbody2D prb = other.attachedRigidbody;
        bool stomp = other.bounds.min.y > col.bounds.center.y && prb.linearVelocity.y <= 0.1f;

        if (stomp)
        {
            prb.linearVelocity = new Vector2(prb.linearVelocity.x, 13f);
            GameManager.Instance.AddCoins(3);
            Sfx.PlayStomp();
            Fx.Burst(transform.position, Color.white);
            CameraController.Shake(0.1f, 0.1f);
            Destroy(gameObject);
        }
        else
        {
            GameManager.Instance.GameOver();
        }
    }
}