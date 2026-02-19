using UnityEngine;

public class AIPaddleController : MonoBehaviour
{
    public float speed = 10f;
    public BallController ball;

    public float yOffset = 0f;
    public float deadZone = 0.1f;

    private float minY;
    private float maxY;

    void Start()
    {
        if (ball == null)
            ball = FindFirstObjectByType<BallController>();

        float camHalfHeight = Camera.main.orthographicSize;
        float camY = Camera.main.transform.position.y;

        float halfPaddleHeight = GetComponent<SpriteRenderer>().bounds.extents.y;
        minY = (camY - camHalfHeight) + halfPaddleHeight;
        maxY = (camY + camHalfHeight) - halfPaddleHeight;
    }

    void Update()
    {
        if (ball == null) return;

        float targetY = ball.transform.position.y + yOffset;

        if (Mathf.Abs(transform.position.y - targetY) < deadZone)
            return;

        Vector3 targetPos = new Vector3(transform.position.x, targetY, transform.position.z);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime
        );
        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }
}
