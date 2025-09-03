using UnityEngine;

public class CarSpawnner : MonoBehaviour
{  
    public float spawnZ = 60f;
    public float initialInterval = 2.5f; // slower start
    public float minInterval = 1.2f;  // faster at high speed
    public int maxObstacles = 8;      // prevent overcrowding

    
    [Range(0f, 1f)] public float switchlaneChance = 0.15f; 
    [Range(0f, 1f)] public float moveChance = 0.3f;

    [Header("Forward Movement")]
    public float minForwardSpeed = 2f;
    public float maxForwardSpeed = 5f;
    public int maxCap = 9;            // maximum cap
    public float increaseInterval = 10f; // every 10s, increase by 1

    float obstacleIncreaseTimer; // internal timer

    float timer;
    public PlayerController player;
    public GameObject[] enemyCarPrefabs;
    void Start()
    {
        timer = 0f; // force first spawn
        obstacleIncreaseTimer = increaseInterval;
        if (player == null)
            player = GameObject.FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.State.Running) return;
        obstacleIncreaseTimer -= Time.deltaTime;
        if (obstacleIncreaseTimer <= 0f)
        {
            if (maxObstacles < maxCap)
                maxObstacles++;

            obstacleIncreaseTimer = increaseInterval; // reset timer
        }

        if (timer <= 0f)
        {
           
            if (GameObject.FindGameObjectsWithTag("Obstacle").Length < maxObstacles)
                SpawnOne();

            
            float t = Mathf.InverseLerp(GameManager.Instance.startSpeed, GameManager.Instance.maxSpeed, GameManager.Instance.CurrentSpeed);
            float next = Mathf.Lerp(initialInterval, minInterval, t);
            timer = next;
        }

        timer -= Time.deltaTime;
    }

    void SpawnOne()
    {
      
        int lane = Random.Range(0, player.noOfLanes);
        float x = -((player.noOfLanes - 1) * 0.5f) * player.laneSpacing + lane * player.laneSpacing;
        Vector3 pos = new Vector3(x, 0.6f, spawnZ);

        
        if (enemyCarPrefabs.Length == 0) return;
        GameObject prefab = enemyCarPrefabs[Random.Range(0, enemyCarPrefabs.Length)];

      
        GameObject obs = Instantiate(prefab, pos, Quaternion.identity);
        obs.tag = "Obstacle"; 

        enemyCar obsScript = obs.GetComponent<enemyCar>();
        obsScript.noOflanes = player.noOfLanes;
        obsScript.laneSpacing = player.laneSpacing;

        
        obsScript.canSwitchLanes = (Random.value < switchlaneChance);


        float forwardSpeed;

        // Most cars are slower than player (so you overtake them)
        if (Random.value < 0.8f)
        {
            forwardSpeed = Random.Range(minForwardSpeed, GameManager.Instance.CurrentSpeed * 0.7f);
        }
        else
        {
            // Some cars are faster (so they pull ahead)
            forwardSpeed = Random.Range(GameManager.Instance.CurrentSpeed * 1.1f, maxForwardSpeed);
        }

        // assign to obstacle
        obsScript.Speed = forwardSpeed;
    }
}


public class ForwardMover : MonoBehaviour
{
    public float speed = 3f;

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.World);
    }
}
