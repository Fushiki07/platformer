using UnityEngine;

public class Coin : MonoBehaviour
{
    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        Destroy(gameObject, 60f);
    }

    void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 4f) * 0.1f;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.AddCoin();
        Sfx.PlayCoin();
        Fx.Burst(transform.position, new Color(1f, 0.85f, 0.2f));
        Destroy(gameObject);
    }
}