using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    [SerializeField] Sprite[] frames;
    [SerializeField] Sprite jumpFrame;
    [SerializeField] float fps = 8f;

    SpriteRenderer sr;
    Rigidbody2D rb;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (frames.Length == 0) return;

        bool air = rb != null && Mathf.Abs(rb.linearVelocity.y) > 0.5f;
        if (air && jumpFrame != null) { sr.sprite = jumpFrame; return; }

        bool moving = rb == null || Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        if (!moving) { sr.sprite = frames[0]; return; }

        sr.sprite = frames[(int)(Time.time * fps) % frames.Length];
    }
}