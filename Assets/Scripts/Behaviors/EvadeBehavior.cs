using UnityEngine;

public class Evade : MonoBehaviour, ISteeringBehavior
{
    [SerializeField] private Rigidbody threat;
    [SerializeField] private float weight = 1.5f;
    [SerializeField] private float detectionRadius = 6f;
    [SerializeField] private float dangerRadius = 2f;
    [SerializeField] private float maxPredictionTime = 1f;

    private Vector3 predictedPosition;
    private bool threatDetected;

    public float Weight => weight;

    public Vector3 GetDesiredVelocity(SteeringController agent)
    {
        threatDetected = false;

        if (threat == null)
        {
            return Vector3.zero;
        }
            
        Vector3 directionToThreat = threat.position - agent.Position;
        directionToThreat.y = 0;

        float distance = directionToThreat.magnitude;

        if (distance > detectionRadius)
        {
            return Vector3.zero;
        }
            
        threatDetected = true;

        Vector3 threatVelocity = threat.linearVelocity;
        threatVelocity.y = 0;

        float totalSpeed = agent.Velocity.magnitude + threatVelocity.magnitude;
        float predictionTime = Mathf.Min(distance / Mathf.Max(totalSpeed, 0.01f), maxPredictionTime);
        predictedPosition = threat.position + threatVelocity * predictionTime;

        Vector3 direction = agent.Position - predictedPosition;
        direction.y = 0;

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = -directionToThreat;
        }

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = transform.right;
        }
            
        float influence = Mathf.InverseLerp(detectionRadius, dangerRadius, distance);

        return direction.normalized * agent.MaxSpeed * influence;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.indianRed;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.mediumVioletRed;
        Gizmos.DrawWireSphere(transform.position, dangerRadius);

        if (threatDetected == true && threat != null)
        {
            Gizmos.color = Color.softYellow;
            Gizmos.DrawSphere(predictedPosition, 0.2f);
            Gizmos.DrawLine(threat.position, predictedPosition);
        }
    }
}