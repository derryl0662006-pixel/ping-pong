using UnityEngine;

public class OpponentAI : MonoBehaviour
{
    public enum Difficulty { Easy, Medium, Hard }

    [Header("Difficulty Settings")]
    [SerializeField] private Difficulty difficulty = Difficulty.Medium;
    
    private Rigidbody2D rb;
    private GameObject ball;
    
    private float currentSpeed;
    private float tolerance;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ball = GameObject.FindGameObjectWithTag("ball");
        SetDifficultySettings();
    }

    void FixedUpdate()
    {
        if (ball == null)
        {
            ball = GameObject.FindGameObjectWithTag("ball");
            return;
        }

        // Update settings setiap saat (agar bisa ganti difficulty saat game jalan di editor)
        SetDifficultySettings();

        // AI mengikuti posisi sumbu Y bola dengan toleransi
        if (ball.transform.position.y > transform.position.y + tolerance)
        {
            rb.linearVelocity = new Vector2(0, currentSpeed);
        }
        else if (ball.transform.position.y < transform.position.y - tolerance)
        {
            rb.linearVelocity = new Vector2(0, -currentSpeed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void SetDifficultySettings()
    {
        switch (difficulty)
        {
            case Difficulty.Easy:
                currentSpeed = 6f;    // Lebih lambat
                tolerance = 1.0f;     // Lebih cuek
                break;
            case Difficulty.Medium:
                currentSpeed = 10f;   // Sedang
                tolerance = 0.5f;     // Normal
                break;
            case Difficulty.Hard:
                currentSpeed = 15f;   // Sangat cepat
                tolerance = 0.1f;     // Sangat akurat
                break;
        }
    }
}
