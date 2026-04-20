using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    public Transform groundCheck;
    float groundDistance = 0.2f;
    public LayerMask groundMask;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; // Prevent rotation
    }

    public float speed = 10f;
    public float jump = 10f;
    
    public bool isGrounded;
    public bool canJump;

    public bool Ladder;

    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    public float acceleration = 1f;
    private float x;
    private float y;

    public float CoyoteTime = 0.2f;
    private float coyoteTimeCounter;

    [SerializeField] SlowTimeOverlay slowTimeOverlay;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ladder"))
        {
            Ladder = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ladder"))
        {
            Ladder = false;
        }
    }
    void Update()
    {
        x = 0;
        y = 0;

        if (Keyboard.current.aKey.isPressed) { x -= speed; }
        if (Keyboard.current.dKey.isPressed) { x += speed; }
        if (Ladder)
        {
            if (Keyboard.current.sKey.isPressed) { y -= speed; }
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, y);
        }
        else
        {
            rb.gravityScale = 1;
        }

        if (Keyboard.current.spaceKey.isPressed && coyoteTimeCounter > 0f)
        {
            Jump();
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            print("E pressed");
            StartCoroutine(SlowTime());
        }
    }
    IEnumerator SlowTime()
    {
        GlobalFlags.Instance.isSlow = true;
        yield return new WaitForSeconds(10f);
        GlobalFlags.Instance.isSlow = false;
    }
    private void FixedUpdate()
    {   
        isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, groundDistance, groundMask);

        if (isGrounded)
        {   
            coyoteTimeCounter = CoyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.unscaledDeltaTime;
        }

        float timeComp = 1f / Mathf.Max(Time.timeScale, 0.01f);

        float targetX = Mathf.Lerp(rb.linearVelocity.x, x, acceleration * Time.deltaTime * timeComp * 10);
        rb.linearVelocity = new Vector2(targetX, rb.linearVelocity.y);


        if (rb.linearVelocity.y < 0)
        {
            // Falling → increase gravity
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime * timeComp;
        }
        else if (rb.linearVelocity.y > 0 && !Keyboard.current.spaceKey.isPressed)
        {
            // Jump released early → shorter jump
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime * timeComp;
        }
    }

    public void Jump()
    {
        float timeComp = 1f / Mathf.Max(Time.timeScale, 0.01f);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump * timeComp);
    }

}
