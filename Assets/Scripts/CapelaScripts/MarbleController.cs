using UnityEngine;
using UnityEngine.InputSystem;

public class MarbleController : MonoBehaviour
{
    [Header("Player Movement")]
    public float speed = 10f;
    public float jumpSpeed = 400f;
    public float boostSpeed = 20f;
    public float maxSpeed = 30f;
    Vector3 input;
    Rigidbody rb;
    Camera cam;

    private bool isGrown = false;
    private float growTimer = 0f;
    private float growTotalTime = 5f;


    bool isGrounded = false;

    [Header("Particles")]
    public GameObject boostParticles;
    public GameObject growParticles;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        cam = Camera.main;
        if (cam == null)
        {
            cam = FindFirstObjectByType<Camera>();
        }
    }

    void OnBoost()
    {
        //boost in current direction
        //but if we hit our max speed , don't allow boost anymore
        rb.linearVelocity *= boostSpeed;
        Instantiate(boostParticles, transform.position, transform.rotation);

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();
        input = new Vector3(move.x, 0.0f, move.y);
    }

    void OnJump()
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpSpeed);
        }
    }

    void Update()
    {
    }


    public void Grow()
    {
        if (growTimer <= 0)
        {

            transform.localScale *= 2;
            isGrown = true;
            speed = 40f;
            jumpSpeed = 800f;
            Instantiate(growParticles, transform.position, transform.rotation);

        }
        growTimer = growTotalTime;
    }

    public void Float()
    {
        rb.AddForce(Physics.gravity * rb.mass);
    }


    private void GrowCountdown()
    {
        growTimer -= Time.deltaTime;

        if (growTimer <= 0f && isGrown == true)
        {
            Shrink();
            Instantiate(growParticles, transform.position, transform.rotation);
        }
    }

    private void Shrink()
    {
        transform.localScale *= 0.5f;
        isGrown = false;
        speed = 10f;
        jumpSpeed = 400f;
    }

    void FixedUpdate()
    {
        Vector3 moveDirection = cam.transform.right * input.x + cam.transform.forward * input.z;
        moveDirection.y = 0f;
        moveDirection.Normalize();

        if (isGrounded)
        {
            rb.AddForce(moveDirection * speed);
        }

        GrowCountdown();
    }

    void OnCollisionStay(Collision collisionInfo)
    {
        if (collisionInfo.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }
    void OnCollisionExit(Collision collisionInfo)
    {
        if (collisionInfo.gameObject.tag == "Ground")
        {
            isGrounded = false;
        }
    }
}

