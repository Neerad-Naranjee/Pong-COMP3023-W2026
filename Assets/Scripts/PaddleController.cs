using UnityEngine;

public class PaddleController : MonoBehaviour
{
    [Header("Paddle Movement")]
    public float speed = 10f;

    [Header("Movement Input")]
    public KeyCode upKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;
    private float minY;
    private float maxY;

    void Start()
    {
        float camHalfHeight = Camera.main.orthographicSize;
        float camY = Camera.main.transform.position.y;
        float halfPaddleHeight = GetComponent<SpriteRenderer>().bounds.extents.y;
        minY = (camY - camHalfHeight) + halfPaddleHeight;
        maxY = (camY + camHalfHeight) - halfPaddleHeight;
    }

    void Update()
    {
        float move = 0f;

        if (Input.GetKey(upKey)) move = 1f;
        else if (Input.GetKey(downKey)) move = -1f;

        Vector3 pos = transform.position;
        pos.y += move * speed * Time.deltaTime;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }
}
