using UnityEngine;

public class Obstaclespawnner : MonoBehaviour
{
    public PlayerController player;

    public GameObject[] Obstacles; 

    
    public float spawnZ = 60f;
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 3f;
    public int maxObstacles = 10; 

    private float timer;

    
    void SpawnOne()
    {
        if (Obstacles.Length == 0) return;

        // Pick random lane
        int lane = Random.Range(0, player.noOfLanes);
        float x = -((player.noOfLanes - 1) * 0.5f) * player.laneSpacing + lane * player.laneSpacing;
        Vector3 pos = new Vector3(x, 0f, spawnZ);

        // Pick random prefab
        GameObject prefab = Obstacles[Random.Range(0, Obstacles.Length)];
        GameObject obs = Instantiate(prefab, pos, Quaternion.identity);
        obs.tag = "StaticObstacle";

        // Add auto destroy script
        if (obs.GetComponent<StaticObstacle>() == null)
            obs.AddComponent<StaticObstacle>();
    }
    void Start()
    {
        timer = 0f;
        if (player == null)
            player = FindObjectOfType<PlayerController>();
    }
    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.State.Running) return;
        foreach (GameObject obs in GameObject.FindGameObjectsWithTag("StaticObstacle"))
        {
            obs.transform.Translate(Vector3.back * GameManager.Instance.CurrentSpeed * Time.deltaTime, Space.World);
        }

        if (timer <= 0f)
        {
            // Check number of active static obstacles
            if (GameObject.FindGameObjectsWithTag("StaticObstacle").Length < maxObstacles)
                SpawnOne();

            timer = Random.Range(minSpawnInterval, maxSpawnInterval);
        }

        timer -= Time.deltaTime;
    }

   
}

// Script to destroy/deactivate when behind player
public class StaticObstacle : MonoBehaviour
{
    void Update()
    {
        if (GameManager.Instance == null) return;

        // Destroy if behind the player
        if (transform.position.z < -10f)
        {
            Destroy(gameObject);
        }
    }
}
