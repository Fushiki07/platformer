using UnityEngine;

public class ParallaxBG : MonoBehaviour
{
    [SerializeField] Transform cam;
    [SerializeField] float factor = 0.3f;
    [SerializeField] float tileWidth = 1.3f;

    void LateUpdate()
    {
        float offset = (cam.position.x * factor) % tileWidth;
        transform.position = new Vector3(cam.position.x - offset, cam.position.y, 5f);
    }
}