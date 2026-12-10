using UnityEngine;

// Na vrstvy pozadí. Do "cam" přetáhni Main Camera.
// Doporučené hodnoty factor: pozadí 0.8 | střed 0 | popředí -0.2
public class Parallax : MonoBehaviour
{
    public Transform cam;
    public float factor = 0.8f;
    Vector3 last;

    void Start() { last = cam.position; }

    void LateUpdate()
    {
        Vector3 d = cam.position - last;
        transform.position += new Vector3(d.x * factor, d.y * factor, 0f);
        last = cam.position;
    }
}
