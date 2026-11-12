
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public Rigidbody stickRigidbody;
    public Transform stickTransform;

    [Header("UI")]
    public Text timerText;
    public Text gameOverText;
    public GameObject gameOverPanel;

    [Header("Game Settings")]
    public float fallAngle = 45f;

    private float survivalTime;
    private bool gameActive;

    private Vector3 startingPosition;
    private Quaternion startingRotation;

    void Start()
    {
        startingPosition = stickTransform.position;
        startingRotation = stickTransform.rotation;

        StartGame();
    }

    void Update()
    {
        if (!gameActive)
            return;

        survivalTime += Time.deltaTime;

        UpdateTimer();
        CheckStickAngle();
    }

    void UpdateTimer()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + survivalTime.ToString("F2");
        }
    }

    void CheckStickAngle()
    {
        float angle = Vector3.Angle(
            stickTransform.up,
            Vector3.up
        );

        if (angle >= fallAngle)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameActive = false;

        stickRigidbody.isKinematic = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (gameOverText != null)
        {
            gameOverText.text =
                "Game Over!\nTime: " +
                survivalTime.ToString("F2") + " seconds";
        }
    }

    public void StartGame()
    {
        survivalTime = 0f;
        gameActive = true;

        stickTransform.position = startingPosition;
        stickTransform.rotation = startingRotation;

        stickRigidbody.isKinematic = false;
        stickRigidbody.velocity = Vector3.zero;
        stickRigidbody.angularVelocity = Vector3.zero;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateTimer();
    }
}
