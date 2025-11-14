using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f; // Velocidade do jogador
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Reinicia o movimento a cada frame
        moveInput = Vector2.zero;

        // Detecta as teclas pressionadas (WASD ou setas)
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            moveInput.y += 1;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            moveInput.y -= 1;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            moveInput.x -= 1;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            moveInput.x += 1;

        // Normaliza o vetor para evitar velocidade extra nas diagonais
        moveInput = moveInput.normalized;
    }

    void FixedUpdate()
    {
        // Move o jogador com base no input
        rb.velocity = moveInput * speed;
    }
}