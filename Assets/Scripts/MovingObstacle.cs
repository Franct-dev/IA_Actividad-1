using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 positionA;
    [SerializeField] private Vector3 positionB;
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private bool beginAtA = true;

    private Rigidbody rb;
    private Vector3 targetPosition;
    private Vector3 startingPosition;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        startingPosition = rb.position;
        positionA += rb.position;
        positionB += rb.position;
        rb.position = beginAtA ? positionA : positionB;
        targetPosition = beginAtA ? positionB : positionA;
    }

    private void FixedUpdate()
    {
        Vector3 positionToMove = Vector3.MoveTowards(rb.position, targetPosition, speed * Time.fixedDeltaTime);

        rb.MovePosition(positionToMove);

        if ((targetPosition - positionToMove).sqrMagnitude <= 0.01f)
        {
            targetPosition = targetPosition == positionA ? positionB : positionA;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (Application.isPlaying == true)
        {
            return;
        }

        Gizmos.color = Color.navajoWhite;
        Vector3 posA = transform.position + positionA;
        Vector3 posB = transform.position + positionB;
        Gizmos.DrawWireSphere(posA, 0.5f);
        Gizmos.DrawWireSphere(posB, 0.5f);
        Gizmos.DrawLine(posA, posB);

    }
#endif
}