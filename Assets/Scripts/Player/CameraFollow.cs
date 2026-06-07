using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float speed = 100f;

    float RotacionX = 0f;
    public Transform Jugador;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float MauseX = Input.GetAxis("Mouse X") * speed * Time.deltaTime;
        float MauseY = Input.GetAxis("Mouse Y") * speed * Time.deltaTime;

        RotacionX -= MauseY;
        RotacionX = Mathf.Clamp(RotacionX, -90f, 90f);

        transform.localRotation = Quaternion.Euler(RotacionX, 0f, 0f);
        Jugador.Rotate(Vector3.up * MauseX);
    }
}