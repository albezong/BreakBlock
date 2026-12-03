using UnityEngine;

// Detecta los choques de la pelota: destruye bloques, cambia el angulo al
// tocar la barra y avisa al GameManager cuando la pelota cae.
public class BallCollision : MonoBehaviour
{
    BallMovement movement;

    void Start()
    {
        movement = GetComponent<BallMovement>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Block"))
        {
            // Se desactiva el collider para que el bloque no cuente dos veces
            collision.collider.enabled = false;
            Destroy(collision.gameObject);

            if (GameManager.Instance != null)
                GameManager.Instance.BlockDestroyed();
        }
        else if (collision.gameObject.GetComponent<PlayerMovement>() != null)
        {
            // El angulo de rebote depende de la parte de la barra que se toco:
            // centro = hacia arriba, orillas = mas inclinado
            float paddleX = collision.transform.position.x;
            float halfWidth = collision.collider.bounds.extents.x;
            float hit = (transform.position.x - paddleX) / halfWidth;
            movement.SetDirection(new Vector2(hit, 1f));
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // La zona de muerte esta debajo de la barra
        if (other.name == "DeathZone" && GameManager.Instance != null)
            GameManager.Instance.BallLost();
    }
}
