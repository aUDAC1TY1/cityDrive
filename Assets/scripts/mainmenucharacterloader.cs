using UnityEngine;

public class MainMenuCharacterLoader : MonoBehaviour
{
    public GameObject players; // Reference to the Players GameObject in the main menu

    private int activePlayerIndex = 0; // Default active character index

    void Start()
    {
        // Load the active character index from PlayerPrefs (default is 0 if not saved)
        activePlayerIndex = PlayerPrefs.GetInt("ActiveCharacter", 0);

        // Get all children of the Players GameObject
        int childCount = players.transform.childCount;

        if (childCount > 0)
        {
            for (int i = 0; i < childCount; i++)
            {
                GameObject player = players.transform.GetChild(i).gameObject;

                // Activate only the active character
                player.SetActive(i == activePlayerIndex);
            }
        }
        else
        {
            Debug.LogError("No characters found under the Players GameObject!");
        }
    }
}

