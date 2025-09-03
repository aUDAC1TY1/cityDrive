using TMPro;
using UnityEngine;
using System.Collections;
using DG.Tweening;

public class HUD : MonoBehaviour
{
    
    public GameObject MAINMENU;   // Reference in Inspector
    public GameObject InGamePanel;       // Reference in Inspector

    public TextMeshProUGUI speedmetertxt;
    public TextMeshProUGUI distancetxt;
    public TextMeshProUGUI scoretext;
    public TextMeshProUGUI closecalltext;

    private Coroutine closecallRoutine;

   
    public TextMeshProUGUI mainmenuHighScoreText;
    public TextMeshProUGUI mainmenudistancetxt;
    public TextMeshProUGUI totalpointstxt; // New: display Total Points

    
    public TextMeshProUGUI GOcurrentscoretext;
    public TextMeshProUGUI GOhighscoreTXT;
    public GameObject shoppanel;
    private bool shopOpen = false; // ne
    public GameObject settingspanel;
   public  CameraSwitcher camsw;
    public float duration = 0.4f;
    public float startScale = 0.5f;
    public Ease easeOut = Ease.InBack;


    void Start()
    {
        if (closecalltext != null)
            closecalltext.gameObject.SetActive(false);


        if (MAINMENU != null) MAINMENU.SetActive(true);
        if (InGamePanel != null) InGamePanel.SetActive(false);

        refreshscores();
        refreshtP();
    }
    void Update()
    {
        if (GameManager.Instance == null) return;

        // computed flags
        bool isIdle = GameManager.Instance.CurrentState == GameManager.State.Idle;
        bool exitActive = ExitPanelController.ExitPanelActive;
        bool pauseActive = ExitPanelController.PausePanelActive;
        bool settingsOpen = settingspanel != null && settingspanel.activeSelf;

        // show MAINMENU only when game is idle and no shop/settings/exit are open
        bool showMainMenu = isIdle && !exitActive && !shopOpen && !settingsOpen;

        if (MAINMENU != null)
            MAINMENU.SetActive(showMainMenu);

        // InGamePanel is active only when game is running and pause panel is not active
        if (InGamePanel != null)
            InGamePanel.SetActive(GameManager.Instance.CurrentState == GameManager.State.Running && !pauseActive);

        // Update HUD texts
        speedmetertxt.text = $"Speed: {GameManager.Instance.CurrentSpeed:F1} m/s";
        distancetxt.text = $"Distance: {Mathf.FloorToInt(GameManager.Instance.distance)} m";
        scoretext.text = $"Score: {GameManager.Instance.score}";
    }


    public void settings()
    {
        if (settingspanel == null) return;

        settingspanel.SetActive(true);
        MAINMENU.SetActive(false);
    }

    public void SettingsBackButton()
    {
        if (settingspanel == null) return;

        // Animate down before closing
        settingspanel.transform.DOScale(startScale, duration)
            .SetEase(easeOut)
            .OnComplete(() =>
            {
                settingspanel.SetActive(false);
                settingspanel.transform.localScale = Vector3.one; // reset for next time

                // show MAINMENU again if allowed (idle and no exit/shop)
                if (GameManager.Instance != null &&
                    GameManager.Instance.CurrentState == GameManager.State.Idle &&
                    !ExitPanelController.ExitPanelActive &&
                    !shopOpen)
                {
                    MAINMENU.SetActive(true);
                }
            });

    }


    public void refreshscores()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        int highDistance = PlayerPrefs.GetInt("HighDistance", 0);

        if (mainmenuHighScoreText != null)
            mainmenuHighScoreText.text = $"High Score: {highScore}";

        if (mainmenudistancetxt != null)
            mainmenudistancetxt.text = $"Longest Distance: {highDistance} m";
    }

    public void refreshtP()
    {
        int totalPoints = PlayerPrefs.GetInt("TotalPoints", 0);
        if (totalpointstxt != null)
            totalpointstxt.text = $"Total Points: {totalPoints}";
    }
     
    public void showGameOverPanel(int finalScore)
    {
        if (GOcurrentscoretext != null)
            GOcurrentscoretext.text = $"Score: {finalScore}";

        if (GOhighscoreTXT != null)
        {
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            GOhighscoreTXT.text = $"High Score: {highScore}";
        }

        
        refreshscores();
        refreshtP(); 
    }

  

    public void showclosecallpopup(int bonusAmount)
    {
        if (closecallRoutine != null)
            StopCoroutine(closecallRoutine);

        closecallRoutine = StartCoroutine(closecallpopuproutine(bonusAmount));
    }

    private IEnumerator closecallpopuproutine(int bonusAmount)
    {
        closecalltext.gameObject.SetActive(true);
        closecalltext.text = $"+{bonusAmount} Bonus – Close call!";
        Color c = closecalltext.color;
        c.a = 1f;
        closecalltext.color = c;

        float duration = 2f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / duration);
            c.a = alpha;
            closecalltext.color = c;
            yield return null;
        }

        closecalltext.gameObject.SetActive(false);
    }
    public void openshop()
    {
        shopOpen = true;
        camsw.SwitchToTarget();
        shoppanel.SetActive(true);
        MAINMENU.SetActive(false);
    }
    public void CloseShop()
    {
        shopOpen = false;
        shoppanel.SetActive(false);
        MAINMENU.SetActive(true);
        
        int totalPoints = PlayerPrefs.GetInt("TotalPoints", 0);
        if (totalpointstxt != null)
            totalpointstxt.text = $"Total Points: {totalPoints}";
    }


}
