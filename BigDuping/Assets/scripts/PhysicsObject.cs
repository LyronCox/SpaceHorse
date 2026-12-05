using System.Collections.Generic;
using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    public float gravityModifier = 1.0f;
    public float minGroundNormalY = .65f;

    protected Vector2 targetVelocity;
    protected bool grounded;
    protected Vector2 groundNormal;
    protected Vector2 velocity;
    protected Rigidbody2D rb2d;
    protected ContactFilter2D contactFilters;
    protected RaycastHit2D[] hitBuffer = new RaycastHit2D[16];
    protected List<RaycastHit2D> hitBufferList =
        new List<RaycastHit2D>(16);

    protected float lastOnGroundTime;

    protected const float minMoveDistance = 0.001f;
    protected const float shellRadius = 0.01f;

    private MovingPlatform groundPlatform;

    private void OnEnable()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    protected virtual void Start()
    {
        contactFilters.useTriggers = false;
        contactFilters.SetLayerMask(
            Physics2D.GetLayerCollisionMask(gameObject.layer)
        );
        contactFilters.useLayerMask = true;

        groundNormal = Vector2.up;
    }

    private void Update()
    {
        targetVelocity = Vector2.zero;
        Move();
    }

    public virtual void Move()
    {
    }

    // Called when the player jumps
    public void ReleaseMovingPlatform()
    {
        groundPlatform = null;
    }

    void FixedUpdate()
    {
        // Carry player with the platform
        if (groundPlatform != null)
        {
            rb2d.position += groundPlatform.DeltaThisStep;
        }

        // Find the platform again during collision checks
        groundPlatform = null;

        velocity += gravityModifier * Physics2D.gravity * Time.fixedDeltaTime;
        velocity.x = targetVelocity.x;

        grounded = false;

        // FIXED: minus sign added
        Vector2 moveAlongGround =
            new Vector2(groundNormal.y, -groundNormal.x);

        Vector2 deltaPosition = velocity * Time.fixedDeltaTime;

        Vector2 move = moveAlongGround * deltaPosition.x;

        Movement(move, false);

        move = Vector2.up * deltaPosition.y;

        Movement(move, true);
    }

    void Movement(Vector2 move, bool yMovement)
    {
        float distance = move.magnitude;

        if (distance > minMoveDistance)
        {
            int count = rb2d.Cast(
                move,
                contactFilters,
                hitBuffer,
                distance + shellRadius
            );

            hitBufferList.Clear();

            for (int i = 0; i < count; ++i)
            {
                hitBufferList.Add(hitBuffer[i]);
            }

            for (int i = 0; i < hitBufferList.Count; i++)
            {
                Vector2 currentNormal = hitBufferList[i].normal;

                if (currentNormal.y > minGroundNormalY)
                {
                    grounded = true;

                    if (yMovement)
                    {
                        groundNormal = currentNormal;

                        // Remember moving platform
                        groundPlatform =
                            hitBufferList[i].rigidbody != null
                            ? hitBufferList[i].rigidbody
                                .GetComponent<MovingPlatform>()
                            : null;

                        currentNormal.x = 0;
                    }
                }

                float projection = Vector2.Dot(
                    velocity,
                    currentNormal
                );

                if (projection < 0)
                {
                    velocity -= projection * currentNormal;
                }

                float modifiedDistance =
                    hitBufferList[i].distance - shellRadius;

                distance = modifiedDistance < distance
                    ? modifiedDistance
                    : distance;
            }
        }

        if (distance > 0)
        {
            rb2d.position += move.normalized * distance;
        }
    }
}