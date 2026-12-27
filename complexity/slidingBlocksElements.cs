using UnityEngine;

public class slidingBlocksElements : MonoBehaviour
{
    public bool isActive = false;
    public float slideSpeed = 3f;

    private bool isMoving = false;
    private Vector3 targetPosition;
    public LayerMask obstacleLayer;

    private Collider blockCollider;

    void Awake()
    {
        blockCollider = GetComponent<Collider>();
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, slideSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 0.001f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }

        if (isActive)
        {
            // Pass local directions based on the block's orientation
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                SlideInDirection(Vector3.up); // Local Forward
            }
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                SlideInDirection(Vector3.down); // Local Back
            }
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                SlideInDirection(Vector3.back); // Local Left
            }
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                SlideInDirection(Vector3.forward); // Local Right
            }
        }
    }

    void OnMouseDown()
    {
        Debug.Log("Clicked: " + gameObject.name);
        removeBlockHighlights remover = transform.parent.GetComponent<removeBlockHighlights>();
        remover.unlight(transform.name);

        if (transform.parent.name == "blocks")
        {
            // Tutorial hooks if needed
        }
    }

    public void SlideInDirection(Vector3 localDirection)
{
    if (isMoving) return;

    float maxCheckDistance = 50f;
    float skinWidth = 0.03f;      // buffer to avoid flush/overlapping casts on the NEXT move
    float collisionPushback = 0.001f; // extra distance to back off from the obstacle when we actually hit one
    RaycastHit hit;

    Vector3 worldDirection = transform.TransformDirection(localDirection.normalized);

    // Full collider size — no shrink, so we don't create false gaps in the sweep itself
    Vector3 halfExtents = blockCollider.bounds.extents;

    // Start the cast slightly BEHIND this block's own position, so it never begins
    // touching/overlapping a neighbor it just stopped against.
    Vector3 castOrigin = transform.position - worldDirection * skinWidth;

    if (Physics.BoxCast(castOrigin, halfExtents, worldDirection, out hit, transform.rotation, maxCheckDistance + skinWidth, obstacleLayer))
    {
        // Pull back further than just the skin width when we actually collide,
        // so the block visibly stops short instead of landing flush.
        float stopDistance = Mathf.Max(hit.distance - skinWidth - collisionPushback, 0f);
        targetPosition = transform.position + worldDirection * stopDistance;
    }
    else
    {
        // No obstacle — travel the full allowed distance, no pushback needed.
        targetPosition = transform.position + (worldDirection * maxCheckDistance);
    }

    isMoving = true;
}
}