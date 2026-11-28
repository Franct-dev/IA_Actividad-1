using System.Linq;
using UnityEngine;

public class SteeringController : MonoBehaviour
{
    public bool CanMove = false;
    public float MaxSpeed = 4;
    [SerializeField] private float rotationSmoothing = 8;
    [SerializeField] private float maxForce = 12;
    [SerializeField] private float responseTime = 0.25f;

    private Rigidbody rb;
    private ISteeringBehavior[] behaviors;

    public Vector3 Position => rb.position;
    public Vector3 Velocity => rb.linearVelocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        behaviors = GetComponents<ISteeringBehavior>();
    }

    private void FixedUpdate()
    {
        if(CanMove == false)
        {
            return;
        }

        Vector3 combinedVelocity = Vector3.zero;
        float desiredSpeed = 0f;

        foreach (ISteeringBehavior behavior in behaviors)
        {
            if (behavior.Weight <= 0)
            {
                continue;
            }
                
            Vector3 desired = behavior.GetDesiredVelocity(this);
            desired.y = 0;

            combinedVelocity += desired * behavior.Weight;

            desiredSpeed = Mathf.Max(desiredSpeed, desired.magnitude);
        }

        Vector3 desiredVelocity = combinedVelocity.normalized * desiredSpeed;
        desiredVelocity = Vector3.ClampMagnitude(desiredVelocity, MaxSpeed);

        Vector3 steering = GetSteering(desiredVelocity);
        steering = Vector3.ClampMagnitude(steering, maxForce);

        Vector3 velocity = Velocity + steering * Time.fixedDeltaTime;
        velocity.y = 0;
        velocity = Vector3.ClampMagnitude(velocity, MaxSpeed);

        rb.linearVelocity = velocity;

        if (velocity.sqrMagnitude > 0.01f)
        {
            Quaternion rotation = Quaternion.LookRotation(velocity.normalized);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, rotation, Time.fixedDeltaTime * rotationSmoothing));
        }
    }

    private Vector3 GetSteering(Vector3 desiredVelocity)
    {
        return (desiredVelocity - Velocity) / Mathf.Max(responseTime, 0.01f);
    }
}