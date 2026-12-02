using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    public Transform target;
    public float sensitivity = 3f;
    public float distance = 5.2f;
    public float height = 2.05f;
    public float shoulder = 1.15f;

    private float yaw;
    private float pitch;
    void LateUpdate()
    {
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        yaw = Mathf.Repeat(yaw, 360f);
        pitch = Mathf.Clamp(pitch, -30f, 65f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * height;
        Vector3 offset = rotation * new Vector3(shoulder, 0f, -distance);
        transform.position = pivot + offset;
        transform.rotation = rotation;
    }

}
