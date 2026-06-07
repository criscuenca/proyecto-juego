using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] int maxCantidadSaltos = 2;
    [SerializeField] float alturaSaltos = 10f;

    int saltosRestantes;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        saltosRestantes = maxCantidadSaltos;
    }

    void Update()
    {
        Jump();
    }

    public void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && saltosRestantes > 0)
        {
            rb.AddForce(Vector3.up * alturaSaltos, ForceMode.Impulse);

            saltosRestantes--;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            saltosRestantes = maxCantidadSaltos;
        }
    }
}