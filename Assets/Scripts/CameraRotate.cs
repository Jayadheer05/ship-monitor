using UnityEngine;

public class CameraRotate : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        if (Input.GetMouseButton(0)) // left click drag
        {
            float h = Input.GetAxis("Mouse X") * speed;
            float v = Input.GetAxis("Mouse Y") * speed;

            transform.Rotate(Vector3.up, -h, Space.World);
            transform.Rotate(Vector3.right, v, Space.Self);
        }
    }
}