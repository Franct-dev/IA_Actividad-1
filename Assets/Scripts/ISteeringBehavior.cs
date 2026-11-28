using UnityEngine;

public interface ISteeringBehavior
{
    float Weight { get;}

    Vector3 GetDesiredVelocity(SteeringController agent);
}