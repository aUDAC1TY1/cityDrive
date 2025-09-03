using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterLoader : MonoBehaviour
{
    public GameObject players; // Reference to the Players GameObject in the main menu

    private int activePlayerIndex = 0; // Default active character index


    private void Awake()
    {
        // Load the active character index from PlayerPrefs
        int activePlayerIndex = PlayerPrefs.GetInt("ActiveCharacter", 0);

        // Deactivate all characters
        foreach (Transform player in players.transform)
        {
            player.gameObject.SetActive(false);
        }

        // Activate the active character
        GameObject activePlayer = players.transform.GetChild(activePlayerIndex).gameObject;
        activePlayer.SetActive(true);
    }

}
