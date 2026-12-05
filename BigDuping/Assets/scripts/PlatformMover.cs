using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public float speed = 2f;
    public float height = 3f;

    private Rigidbody2D rb;
    private Vector2 startPos;

    public Vector2 DeltaThisStep { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.freezeRotation = true;
    }

    void Start()
    {
        startPos = rb.position;
    }

    void FixedUpdate()
    {
        float newY = startPos.y + Mathf.Sin(Time.fixedTime * speed) * height;
        Vector2 newPosition = new Vector2(startPos.x, newY);

        DeltaThisStep = newPosition - rb.position;
        rb.position = newPosition;   // immediate, so the player's cast sees it
    }
}