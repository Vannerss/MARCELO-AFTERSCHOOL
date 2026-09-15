using UnityEngine;
using UnityEngine.AI;

public class movimiento : MonoBehaviour
{




    public float speed = 5f;
    public float jumpForce = 10f;


    private Rigidbody2D rb;
    private bool isGrounded = false;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }




    void Update()
    {
       
        rb.linearVelocity =new Vector2(speed, rb.linearVelocity.y);


        if (Input.GetKeyDown(KeyCode.Space)) {

            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }

    }
}



