using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMove : MonoBehaviour
{
    int Speed = 10;

    public Rigidbody rb;

    public bool isJumpPressed = false; 

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(h, 0, v) * Speed * Time.deltaTime);
        bool isJumpPressed = Input.GetButtonDown("Jump");
    }
    void FixedUpdate()
    {
        if (isJumpPressed)
        {
            //rb.velocity = new Vector3(0, 10, 0);
        }
    }
}
