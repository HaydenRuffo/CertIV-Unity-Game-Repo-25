using UnityEngine;
using TMPro;
using JetBrains.Rider.Unity.Editor;
using UnityEditor;

public class GameManager : MonoBehaviour
{
    private int points = 0;
    public TMP_Text pointsText;
    public TMP_Text speedText;
    public TMP_Text timerText;
    Rigidbody playerRb;

    private float timer = 0f;

    public void Start()
    {
        playerRb = FindFirstObjectByType<MarbleController>().GetComponent<Rigidbody>();
    }

    public void Update()
    {
        if (speedText != null)
        {
            speedText.text = "Speed: " + playerRb.linearVelocity.magnitude.ToString("F1") + " m/s";
        }

        UpdateTimer();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(Time.timeScale == 0)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;  
    }

    public void Resume()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UpdateTimer()
    {
        timer += Time.deltaTime;
        if (timerText != null)
        {
            timerText.text = "Time: " + timer.ToString("F2") + " s";
        }
    }

    public int AddPoints(int earnt)
    {
        points += earnt;

        if (pointsText != null)
        {
            pointsText.text = "Score: " + points;
        }

        return points;
    }

    public void PrintPoints()
    {
        Debug.Log("Points = " + points);
    }
}