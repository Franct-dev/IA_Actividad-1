using UnityEngine;

public class Arrive : MonoBehaviour, ISteeringBehavior
{
    public Transform Target;
    [SerializeField] private float weight = 1f;
    [SerializeField] private float slowingRadius = 4f;
    [SerializeField] private float stoppingRadius = 0.2f;

    public float Weight => weight;

    public Vector3 GetDesiredVelocity(SteeringController agent)
    {
        if (Target == null)
        {
            return Vector3.zero;
        }
            
        Vector3 direction = Target.position - agent.Position;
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
        if (Target == null)
        {
            return;
        }
            
        Gizmos.color = Color.forestGreen;
        Gizmos.DrawWireSphere(Target.position, slowingRadius);
        Gizmos.DrawWireSphere(Target.position, stoppingRadius);
    }
}