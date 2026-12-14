using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    public Rigidbody2D rb;
    public Vector2 InputKey;
    public float moveSpeed;
    public float jumpForce;
    public LayerMask groundLayers;
    public bool isGrounded;

    // Update is called once per frame
    void Update()
    {
        //returns either -1 or 1 on the x based on the player pressing left (-1) or right (1)
        InputKey = new Vector2(Input.GetAxis("Horizontal"), 0);

        if(Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(new Vector2(0, jumpForce));
            isGrounded = false;
        }

        if(Physics2D.Raycast(transform.position, -transform.up, 0.51f, groundLayers))
        {
            Debug.DrawRay(transform.position, -transform.up * 0.51f, Color.green);
            isGrounded = true;
        }
    }

    void FixedUpdate()
    {
        rb.AddForce(InputKey * moveSpeed);
    }
}
