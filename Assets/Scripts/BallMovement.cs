using UnityEngine;

// Controla el movimiento de la pelota: espera sobre la barra hasta que se
// presiona ESPACIO y despues se mueve siempre a la misma velocidad.
public class BallMovement : MonoBehaviour
{
    [SerializeField] float speed = 6f;        // Velocidad constante de la pelota
    [SerializeField] Transform player;        // Barra del jugador
    [SerializeField] float offsetY = 0.42f;   // Distancia de la pelota sobre la barra

    Rigidbody2D rb;
    bool launched;
    float baseSpeed;   // Velocidad inicial del nivel

    public float BaseSpeed => baseSpeed;
    public float CurrentSpeed => speed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        baseSpeed = speed;
    }

    void Start()
    {
        if (player == null) player = GameObject.Find("Player").transform;
        ResetBall();
    }

    void Update()
    {
        if (!launched)
        {
            // Mientras no se lanza, la pelota sigue a la barra
            transform.position = player.position + new Vector3(0f, offsetY, 0f);

            if (Input.GetKeyDown(KeyCode.Space))
                Launch();
        }
    }

    void FixedUpdate()
    {
        if (!launched) return;

        Vector2 dir = rb.linearVelocity.normalized;
        if (dir == Vector2.zero) dir = Vector2.up;

        // Evita que la pelota quede rebotando casi en horizontal
        if (Mathf.Abs(dir.y) < 0.3f)
        {
            dir.y = dir.y >= 0f ? 0.3f : -0.3f;
            dir.Normalize();
        }

        // Mantiene la velocidad siempre constante
        rb.linearVelocity = dir * speed;
    }

    void Launch()
    {
        launched = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        Vector2 dir = new Vector2(Random.Range(-0.5f, 0.5f), 1f).normalized;
        rb.linearVelocity = dir * speed;
    }

    // Cambia la direccion de la pelota (la usa BallCollision al tocar la barra)
    public void SetDirection(Vector2 dir)
    {
        rb.linearVelocity = dir.normalized * speed;
    }

    // Cambia la velocidad (la usa el GameManager para el aumento progresivo)
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    // Regresa la pelota a la barra, lista para lanzarse otra vez
    public void ResetBall()
    {
        launched = false;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }
}
