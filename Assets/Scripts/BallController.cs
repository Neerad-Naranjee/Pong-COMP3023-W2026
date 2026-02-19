using UnityEngine;

public class BallController : MonoBehaviour
{
    public float initialSpeed = 5f;

    [Header("Curve Ball")]
    public float curveStrength = 2.5f;

    private Rigidbody2D rb;
    private Vector3 startPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
    }

    void Start()
    {
        Launch();
    }

    void Launch()
    {
        Vector2 dir = new Vector2(
            Random.value < 0.5f ? -1f : 1f,
            Random.Range(-0.5f, 0.5f)
        ).normalized;

        rb.linearVelocity = dir * initialSpeed;
    }

    public void ResetAndLaunch()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = startPos;
        Launch();
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
            rb.linearVelocity = rb.linearVelocity.normalized * initialSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Paddle"))
            return;

        Transform paddle = collision.collider.transform;
        float paddleHalfHeight = collision.collider.bounds.extents.y;
        if (paddleHalfHeight <= 0.0001f) return;

        float offset = (transform.position.y - paddle.position.y) / paddleHalfHeight;
        offset = Mathf.Clamp(offset, -1f, 1f);

        Vector2 v = rb.linearVelocity;

        v.y += offset * curveStrength;
        rb.linearVelocity = v.normalized * initialSpeed;
    }
}
