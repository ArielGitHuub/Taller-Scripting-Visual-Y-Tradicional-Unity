using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 10f; // Velocidad de movimiento
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        // Obtenemos la referencia al componente Rigidbody2D
        rb = GetComponent<Rigidbody2D>();

        // Tip: Para que la nave no rote locamente al chocar:
        rb.freezeRotation = true;

        // Tip: Pon el Gravity Scale en 0 en el Inspector para que no se "caiga"
        rb.gravityScale = 0f;
    }

    void Update()
    {
        // Capturamos el input de WASD o flechas
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(moveX, moveY).normalized;
    }

    void FixedUpdate()
    {
        // Aplicamos el movimiento al Rigidbody2D (mejor para física que usar el Transform)
        rb.linearVelocity = moveInput * speed;
    }
}