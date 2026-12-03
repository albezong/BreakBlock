using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Controla el estado de la partida: bloques restantes, vidas, aumento de
// velocidad de la pelota y cambio de escenas (siguiente nivel / Game Over).
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Valores "static": se conservan al pasar de un nivel a otro
    public static int lives = 3;              // Vidas del jugador
    public static float speedBonus = 0f;      // Velocidad extra ganada en la partida

    [SerializeField] string nextScene = "Level2";   // Escena que sigue al terminar el nivel

    [Header("Aumento de velocidad")]
    [SerializeField] int blocksPerSpeedUp = 5;      // Cada cuantos bloques sube la velocidad
    [SerializeField] float speedIncrease = 0.5f;    // Cuanto sube cada vez
    [SerializeField] float maxSpeed = 11f;          // Limite para que no sea injugable

    [Header("Interfaz")]
    [SerializeField] Text livesText;
    [SerializeField] Text speedText;

    BallMovement ball;
    int blocksLeft;
    int blocksDestroyed;

    // Reinicia la partida (se llama al presionar JUGAR o REINTENTAR)
    public static void ResetGame()
    {
        lives = 3;
        speedBonus = 0f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        ResetGame();
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        blocksLeft = GameObject.FindGameObjectsWithTag("Block").Length;
        ball = GameObject.Find("ball_0").GetComponent<BallMovement>();
        ApplySpeed();
        UpdateUI();
    }

    public void BlockDestroyed()
    {
        blocksLeft--;
        blocksDestroyed++;

        // Sistema de aumento de velocidad: cada X bloques destruidos
        if (blocksDestroyed % blocksPerSpeedUp == 0)
        {
            speedBonus += speedIncrease;
            ApplySpeed();
            UpdateUI();
        }

        if (blocksLeft <= 0)
            SceneManager.LoadScene(nextScene);
    }

    public void BallLost()
    {
        // Sistema de vidas: se pierde una vida cada vez que cae la pelota
        lives--;
        UpdateUI();

        if (lives <= 0)
            SceneManager.LoadScene("GameOver");
        else
            ball.ResetBall();   // La pelota regresa a la barra
    }

    void ApplySpeed()
    {
        // Velocidad base del nivel + bonus, sin pasar del limite
        float newSpeed = Mathf.Min(ball.BaseSpeed + speedBonus, maxSpeed);
        ball.SetSpeed(newSpeed);
    }

    void UpdateUI()
    {
        if (livesText != null) livesText.text = "VIDAS: " + lives;
        if (speedText != null) speedText.text = "VELOCIDAD: " + ball.CurrentSpeed.ToString("0.0");
    }
}
