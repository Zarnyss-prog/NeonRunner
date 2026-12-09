using UnityEngine;

// Na Main Camera. Plynule sleduje hráče.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smooth = 5f;
    public float yOffset = 1f;

    void LateUpdate()
    {
        Vector3 goal = new Vector3(target.position.x, target.position.y + yOffset, -10f);
        transform.position = Vector3.Lerp(transform.position, goal, smooth * Time.deltaTime);
    }
}
