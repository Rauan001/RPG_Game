using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private bool isCommandMoving = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!isCommandMoving) // обычное управление
        {
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    // 🔥 вызываем из командной строки
    public void MoveCommand(Vector2 dir)
    {
        movement = dir;
        isCommandMoving = true;

        Invoke("StopMove", 0.5f); // двигается 0.5 секунды
    }

    void StopMove()
    {
        movement = Vector2.zero;
        isCommandMoving = false;
    }
}