using UnityEngine;

public class Mover : MonoBehaviour
{
    public PlayerAnimation PlayerAnimation;
    public Rigidbody rigidbody;

    public float speed = 3.0f;
    public float runSpeed = 10.0f;
    public float jumpForce = 5.0f;

    public bool isGrounded = true;

    private Vector3 moveDirection;
    private bool isRunning;
    private bool jumpRequested;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Движение
        float x = 0;
        float z = 0;

        if (Input.GetKey(KeyCode.W)) z = 1;
        if (Input.GetKey(KeyCode.S)) z = -1;
        if (Input.GetKey(KeyCode.A)) x = -1;
        if (Input.GetKey(KeyCode.D)) x = 1;

        moveDirection = new Vector3(x, 0, z).normalized;

        bool isMoving = moveDirection != Vector3.zero;

        // Бег
        isRunning = isMoving && Input.GetKey(KeyCode.LeftShift);

        // Прыжок
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            isGrounded = false;
            jumpRequested = true;
        }

        // Анимации
        PlayerAnimation.Jump(!isGrounded);

        PlayerAnimation.Run(isGrounded && isRunning);

        PlayerAnimation.Walk(isGrounded && isMoving && !isRunning);

        PlayerAnimation.Idle(isGrounded && !isMoving);
    }

    void FixedUpdate()
    {
        // Скорость движения
        float currentSpeed = isRunning ? runSpeed : speed;

        // Сохраняем вертикальную скорость прыжка
        rigidbody.velocity = new Vector3(
            moveDirection.x * currentSpeed,
            rigidbody.velocity.y,
            moveDirection.z * currentSpeed
        );

        // Выполняем прыжок
        if (jumpRequested)
        {
            rigidbody.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );

            jumpRequested = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
