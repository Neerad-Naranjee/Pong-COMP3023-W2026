using UnityEngine;

public class BallController : MonoBehaviour
{
    public float initialSpeed = 5f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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

    void FixedUpdate()
    {
        rb.linearVelocity = rb.linearVelocity.normalized * initialSpeed;
    }
}
