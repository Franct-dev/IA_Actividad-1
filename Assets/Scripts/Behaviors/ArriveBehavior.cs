using UnityEngine;

public class Arrive : MonoBehaviour, ISteeringBehavior
{
    [SerializeField] private Transform target;
    [SerializeField] private float weight = 1f;
    [SerializeField] private float slowingRadius = 4f;
    [SerializeField] private float stoppingRadius = 0.2f;

    public float Weight => weight;

    public Vector3 GetDesiredVelocity(SteeringController agent)
    {
        if (target == null)
        {
            return Vector3.zero;
        }
            
        Vector3 direction = target.position - agent.Position;
        direction.y = 0;

        float distance = direction.magnitude;

        if (distance <= stoppingRadius)
        {
            return Vector3.zero;
        }
           
        float speed = agent.MaxSpeed;

        if (distance < slowingRadius)
        {
            speed *= distance / slowingRadius;
        }

        return direction.normalized * speed;
    }

    private void OnDrawGizmos()
    {
        if (target == null)
        {
            return;
        }
            
        Gizmos.color = Color.forestGreen;
        Gizmos.DrawWireSphere(target.position, slowingRadius);
        Gizmos.DrawWireSphere(target.position, stoppingRadius);
    }
}