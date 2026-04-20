using UnityEngine;

public class fall : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private int ogY = 4;
    private int ogX = 3;

    public float y;

    private void FixedUpdate()
    {
        float multiplier = GlobalFlags.Instance.isSlow
        ? GlobalFlags.Instance.TimeSlowScale : 1f;

        float y = -10f;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, y * multiplier);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Player"))
        {
            falling();
            GoBack();
        }
    }
    private void falling()
    {
        rb.linearVelocity = Vector2.zero;
    }
    private void GoBack()
    {
        rb.position = new Vector2(ogX, ogY);
    }
}
