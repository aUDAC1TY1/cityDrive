using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CloseCall : MonoBehaviour
{
    public int BP = 10;
    bool PlayerInsideTrigger = false;
    enemyCar parentObstacle;

    void Start()
    {
        parentObstacle = GetComponentInParent<enemyCar>();
        
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInsideTrigger = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (!PlayerInsideTrigger) return;

        if (other.CompareTag("Player") && parentObstacle != null)
        {
           
            if (GameManager.Instance.CurrentState != GameManager.State.Running)
                return;

           
            if (!parentObstacle.collided && !parentObstacle.closecallcounted)
            {
                parentObstacle.closecallcounted = true;

               
                GameManager.Instance.AddBonus(BP);

               
                HUD hud = FindObjectOfType<HUD>();
                if (hud != null)
                    hud.showclosecallpopup(BP);
                if (AudioManager.Instance != null && AudioManager.Instance.WhooshSound != null)
                {
                    AudioManager.Instance.backgroundsound.PlayOneShot(AudioManager.Instance.WhooshSound);
                }

                Debug.Log($"+{BP} Close call!");
            }
        }

        PlayerInsideTrigger = false;
    }

}
