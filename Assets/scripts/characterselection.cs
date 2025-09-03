using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelection : MonoBehaviour
{
    [Header("References")]
    public GameObject players;         // Parent object of all player skins
    public GameObject rightButton;
    public GameObject leftButton;
    public GameObject buyButton;
    public GameObject selectButton;
    public TMP_Text totalPointsText;   // Text to display Total Points
    public TMP_Text priceText;         // Text to display price/status

    [Header("Character Prices")]
    public int[] characterPrices;      // Set manually in Inspector

    private int currentIndex = 0;      // Currently viewed character
    private int activePlayerIndex = 0; // Currently selected character
    private Transform[] playerList;    // Array of player skins
    private bool[] isCharacterBought;  // Tracks purchased characters
    private int totalPoints;           // Current currency (TotalPoints)

    void Start()
    {
        LoadData();

        int childCount = players.transform.childCount;
        playerList = new Transform[childCount];
        isCharacterBought = new bool[childCount];

        if (characterPrices.Length != childCount)
        {
            Debug.LogError("Character prices array length must match number of characters.");
            return;
        }

        for (int i = 0; i < childCount; i++)
        {
            playerList[i] = players.transform.GetChild(i);
            playerList[i].gameObject.SetActive(false);
            isCharacterBought[i] = PlayerPrefs.GetInt("CharacterBought_" + i, i == 0 ? 1 : 0) == 1;
        }

        activePlayerIndex = PlayerPrefs.GetInt("ActiveCharacter", 0);
        currentIndex = activePlayerIndex;
        playerList[activePlayerIndex].gameObject.SetActive(true);

        UpdateUI();

        rightButton.GetComponent<Button>().onClick.AddListener(() => ChangeCharacter(1));
        leftButton.GetComponent<Button>().onClick.AddListener(() => ChangeCharacter(-1));
        buyButton.GetComponent<Button>().onClick.AddListener(BuyCharacter);
        selectButton.GetComponent<Button>().onClick.AddListener(SelectCharacter);
    }

    public void ChangeCharacter(int direction)
    {
        AudioManager.Instance.PlayButtonClick();

        playerList[currentIndex].gameObject.SetActive(false);
        currentIndex = (currentIndex + direction + playerList.Length) % playerList.Length;
        playerList[currentIndex].gameObject.SetActive(true);
        UpdateUI();
    }

    void BuyCharacter()
    {
        AudioManager.Instance.PlayButtonClick();

        if (isCharacterBought[currentIndex])
        {
            Debug.Log("Character already bought!");
            return;
        }

        if (totalPoints >= characterPrices[currentIndex])
        {
            totalPoints -= characterPrices[currentIndex];
            isCharacterBought[currentIndex] = true;

            PlayerPrefs.SetInt("CharacterBought_" + currentIndex, 1);
            PlayerPrefs.SetInt("TotalPoints", totalPoints);
            PlayerPrefs.Save();

            Debug.Log($"Character {currentIndex} bought!");
            UpdateUI();
        }
        else
        {
            Debug.Log("Not enough points to buy this character!");
        }
    }

    public void SelectCharacter()
    {
        AudioManager.Instance.PlayButtonClick();

        if (isCharacterBought[currentIndex])
        {
            activePlayerIndex = currentIndex;
            PlayerPrefs.SetInt("ActiveCharacter", activePlayerIndex);
            PlayerPrefs.Save();

            Debug.Log($"Character {currentIndex} set as active!");
            UpdateUI();
        }
    }
    public void OpenCharacterPanel()
    {
        AudioManager.Instance.PlayButtonClick();

        // Deactivate all skins
        foreach (Transform player in playerList)
            player.gameObject.SetActive(false);

        // Start from first skin
        currentIndex = 0;
        playerList[currentIndex].gameObject.SetActive(true);

        UpdateUI();
    }

    void UpdateUI()
    {
        totalPointsText.text = $"Total Points: {totalPoints}";

        if (isCharacterBought[currentIndex])
        {
            if (currentIndex == activePlayerIndex)
            {
                priceText.text = "SELECTED";
                selectButton.SetActive(false);
            }
            else
            {
                priceText.text = "OWNED";
                selectButton.SetActive(true);
            }
            buyButton.SetActive(false);
        }
        else
        {
            priceText.text = "Price: " + characterPrices[currentIndex];
            buyButton.SetActive(true);
            selectButton.SetActive(false);
        }
    }

    void LoadData()
    {
        totalPoints = PlayerPrefs.GetInt("TotalPoints", 0);
        activePlayerIndex = PlayerPrefs.GetInt("ActiveCharacter", 0);
    }

    public void CloseCharacterPanel()
    {
        foreach (Transform player in playerList)
            player.gameObject.SetActive(false);

        activePlayerIndex = PlayerPrefs.GetInt("ActiveCharacter", 0);
        currentIndex = activePlayerIndex;
        playerList[activePlayerIndex].gameObject.SetActive(true);
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    void OnDisable()
    {
        PlayerPrefs.Save();
    }
}
