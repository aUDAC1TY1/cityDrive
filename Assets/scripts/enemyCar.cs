using UnityEngine;

public class enemyCar : MonoBehaviour
{
    public float despawnZ = -50f;
    public bool canSwitchLanes = false;
    public float laneSpacing = 2f;
    public int noOflanes = 3;
    public float minIntervalbetweenSwitches = 1.5f;
    public float MaXIntervalBetweenSwitches = 3f;

    public float Speed = 0f;
    [HideInInspector] public bool closecallcounted = false;
    [HideInInspector] public bool collided = false;
    Transform player; 
   
    float targetX;
    float switchTimer;
    int currentLane;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // Set lane index from spawn position instead of random
        currentLane = Mathf.RoundToInt((transform.position.x + ((noOflanes - 1) * 0.5f) * laneSpacing) / laneSpacing);
        targetX = transform.position.x;

        if (canSwitchLanes)
            switchTimer = Random.Range(minIntervalbetweenSwitches, MaXIntervalBetweenSwitches);
    }
    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.State.Running)
            return;

        // Move backward in world space (road effect)
        float dz = (GameManager.Instance.CurrentSpeed - Speed) * Time.deltaTime;
        transform.Translate(0, 0, -dz, Space.World);

        // Smooth lane interpolation
        float newX = Mathf.Lerp(transform.position.x, targetX, Time.deltaTime * 5f);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        // Lane switching
        if (canSwitchLanes)
        {
            switchTimer -= Time.deltaTime;
            if (switchTimer <= 0f)
            {
                int newLane;
                do { newLane = Random.Range(0, noOflanes); } while (newLane == currentLane);
                currentLane = newLane;
                targetX = LaneToX(currentLane);
                switchTimer = Random.Range(minIntervalbetweenSwitches, MaXIntervalBetweenSwitches);
            }
        }

        // Despawn
        if (transform.position.z < despawnZ)
            Destroy(gameObject);
    }

    float LaneToX(int laneIndex)
    {
        float start = -((noOflanes - 1) * 0.5f) * laneSpacing;
        return start + laneIndex * laneSpacing;
    }
    public void forceChangeLane()
    {
        int newLane;
        do { newLane = Random.Range(0, noOflanes); } while (newLane == currentLane);
        currentLane = newLane;
        targetX = LaneToX(currentLane);
        switchTimer = Random.Range(minIntervalbetweenSwitches, MaXIntervalBetweenSwitches);
    }

  
}
