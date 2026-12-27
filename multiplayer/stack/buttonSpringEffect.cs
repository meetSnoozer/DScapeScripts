using UnityEngine;

public class buttonSpringEffect : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("How far down the button moves when triggered.")]
    [SerializeField] private float moveDistance = .7f;
    [Tooltip("Speed at which the button moves up and down.")]
    [SerializeField] private float moveSpeed = 5.0f;
    [Tooltip("Tag of the player GameObject.")]
    [SerializeField] private string playerTag = "Player";

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Store the initial local or world position depending on your setup
        // Using localPosition is usually safer if the button is a child of another moving object
        startPosition = transform.localPosition;
        targetPosition = startPosition;
    }

    private void Update()
    {
        // Smoothly interpolate towards the target position every frame
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * moveSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            // Move down along the local Y-axis (or change to Vector3.down for world space)
            targetPosition = startPosition - new Vector3(0, moveDistance, 0);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            // Return to the original starting position
            targetPosition = startPosition;
        }
    }
}