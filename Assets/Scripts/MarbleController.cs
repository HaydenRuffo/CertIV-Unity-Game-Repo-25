using UnityEngine;
using UnityEngine.InputSystem;

public class MarbleController : MonoBehaviour
{
    public float speed = 5;
    public float jumpSpeed = 8;
    Vector3 input;
    Rigidbody rb;
    bool isGrounded = false;
    Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
        if (cam == null)
        {
            cam = FindFirstObjectByType<Camera>();
        }

    }
    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();
        // Debug.Log(move);
        input = new Vector3(move.x, 0.0f, move.y);
    }

    void OnJump(InputValue value)
    {      
        if (!isGrounded) return;
        rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);  

    }

    // Update is called once per frame
    void Update()
    {

    }
    void FixedUpdate()
    {
        Vector3 moveDirection = cam.transform.TransformDirection(input);
        moveDirection.y = 0f;
        moveDirection.Normalize();

        rb.AddForce(input * speed);

        if (isGrounded)
        {
            rb.AddForce(moveDirection * speed);
        }
    } 

    void OnCollisionStay(Collision collisionInfo)
    {
        if (collisionInfo.gameObject.tag == "Ground")
        {
            isGrounded = true;
            Debug.Log("Grounded");
        }
    }
}
