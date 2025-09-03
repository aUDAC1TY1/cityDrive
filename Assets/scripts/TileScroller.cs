using UnityEngine;

public class TileScroller : MonoBehaviour
{
    public float recycletilebehindcamera = -40f;      
    public float tileLength = 30f;      
    public Transform[] RoadTiles;          

    float span; 

    void Start()
    {
        span = tileLength * RoadTiles.Length;
    }

    void Update()
    {
        
        if (GameManager.Instance.CurrentState != GameManager.State.Running) return;
        float dz = GameManager.Instance.CurrentSpeed * Time.deltaTime;

        foreach (var t in RoadTiles)
            t.Translate(0, 0, -dz, Space.World);

        foreach (var t in RoadTiles)
        {
            if (t.position.z < recycletilebehindcamera)
            {
                t.position += Vector3.forward * span;
            }
        }
    }
}
