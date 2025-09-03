using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ObstacleDetector : MonoBehaviour
{
    enemyCar parentObstacle;

    void Start()
    {
        parentObstacle = GetComponentInParent<enemyCar>();

        // Make sure this collider is NOT a trigger
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            enemyCar otherObs = other.GetComponent<enemyCar>();
            if (otherObs != null && otherObs != parentObstacle)
            {
                // If the behind car is faster, slow it down or change lane
                if (otherObs.Speed > parentObstacle.Speed)
                {
                    // Option 1: slow down
                    otherObs.Speed = Mathf.Min(otherObs.Speed, parentObstacle.Speed);

                    // Option 2: lane change
                    if (otherObs.canSwitchLanes)
                        otherObs.forceChangeLane();
                }
            }
        }
    }

}
