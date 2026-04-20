using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnim : MonoBehaviour
{
    public SpriteRenderer lowerHalf;
    public SpriteRenderer upperHalf;
    
    public Player player;

    private bool isAttacking = false;
    private float attackTimer = 0f;
    public float attackDuration = 0.1f;

    private void FixedUpdate()
    {
        float speedx = Mathf.Abs(player.GetComponent<Rigidbody2D>().linearVelocity.x);
        float speedy = Mathf.Abs(player.GetComponent<Rigidbody2D>().linearVelocity.y);

        Color runColor = Color.white;

        if (speedx > 0.1f || speedy > 0.1f)
        {
            float t = Mathf.PingPong(Time.time * 5f, 1f);

            if (t < 0.5f)
                runColor = Color.yellow;
            else
                runColor = new Color(1f, 0.5f, 0f); // orange
        }

        // APPLY TO LOWER (always follows movement)
        lowerHalf.color = runColor;

        // ATTACK INPUT
        if (Mouse.current.leftButton.isPressed && !isAttacking)
        {
            isAttacking = true;
            attackTimer = attackDuration;
        }

        // HANDLE ATTACK STATE
        if (isAttacking)
        {
            upperHalf.color = Color.green;

            attackTimer -= Time.fixedUnscaledDeltaTime;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
            }
        }
        else
        {
            // 🔥 THIS is the sync part
            upperHalf.color = runColor;
        }
    }  
}
