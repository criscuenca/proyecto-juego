using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
   // private int vidas = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private float velocidad = 4f;
    void Start()
    {
        //Debug.Log("La cantidad de vida es " + 3);
    }

    // Update is called once per frame
    void Update()
    {
        Moverse();
    }

    void Moverse()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        transform.Translate(new Vector3(h, 0, v) * velocidad * Time.deltaTime);
    }
}