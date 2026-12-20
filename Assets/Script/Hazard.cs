using UnityEngine;

public class Hazard : MonoBehaviour
{
    void Start() { Destroy(gameObject, 120f); }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) GameManager.Instance.GameOver();
    }
}