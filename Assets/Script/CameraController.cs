using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    static CameraController I;
    float shakeTime, shakeMag;

    void Awake() { I = this; }

    public static void Shake(float duration = 0.15f, float magnitude = 0.15f)
    {
        if (I == null) return;
        I.shakeTime = duration;
        I.shakeMag = magnitude;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 pos = target.position + offset;
        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            pos += (Vector3)(Random.insideUnitCircle * shakeMag);
        }
        transform.position = pos;
    }
}