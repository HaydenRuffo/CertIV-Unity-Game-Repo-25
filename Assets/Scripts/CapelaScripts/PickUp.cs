using UnityEngine;

public class PickUp : MonoBehaviour
{
    public int points = 1;
    public bool isGrowPowerup = false;
    public bool isFloatPowerup = false;
    public GameObject pickUpParticles;


    GameManager gameManager;
    MarbleController marble;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        marble = FindFirstObjectByType<MarbleController>();
    }


    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered Trigger Zone");

        Rigidbody playerRb = other.GetComponent<Rigidbody>();
        playerRb.AddForce(Vector3.up * 300f);

        int total = gameManager.AddPoints(points);
        gameManager.PrintPoints();

        Instantiate(pickUpParticles, transform.position, transform.rotation);

        GrowPlayer(); 

        FloatPlayer();

        Destroy(gameObject);
    }

    void GrowPlayer()
    {
        if (isGrowPowerup == true)
        {
            marble.Grow();
        }
    }

    void FloatPlayer()
    {
        if (isFloatPowerup == true)
        {
            marble.Float();
        }
    }

}
