using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class ExitPanelController : MonoBehaviour
{
    [Header("Assign the Confirm Exit Panel")]
    public GameObject confirmExitPanel;

    [Header("Assign the Pause Panel")]
    public GameObject pausePanel;

    [Header("Assign the Main Menu Panel")]
    public GameObject mainMenuPanel;

    [Header("Assign the In-Game HUD Panel")]
    public GameObject inGamePanel;

    public static bool ExitPanelActive = false;
    public static bool PausePanelActive = false;

    public float openScale = 0.6f;
    public float duration = 0.4f;
    public Ease easeType = Ease.OutBack;

    void Start()
    {
        if (confirmExitPanel != null)
        {
            confirmExitPanel.SetActive(false);
            confirmExitPanel.transform.localScale = Vector3.zero;
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
            pausePanel.transform.localScale = Vector3.zero;
        }

        ExitPanelActive = false;
        PausePanelActive = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameManager.Instance.CurrentState == GameManager.State.Running)
            {
                // Show Pause Panel
                if (!PausePanelActive)
                    OpenPausePanel();
                else
                    ClosePausePanel();
            }
            else
            {
                // Show Exit Panel
                if (!ExitPanelActive)
                    OpenExitPanel();
                else
                    CloseExitPanel();
            }
        }
    }

    #region Exit Panel Methods
    private void OpenExitPanel()
    {
        if (confirmExitPanel == null) return;

        confirmExitPanel.SetActive(true);
        confirmExitPanel.transform.localScale = Vector3.one * openScale;

        confirmExitPanel.transform.DOScale(Vector3.one, duration)
            .SetEase(easeType)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                ExitPanelActive = true;
                if (mainMenuPanel != null)
                    mainMenuPanel.SetActive(false);
                Time.timeScale = 0f;
            });
    }

    private void CloseExitPanel()
    {
        if (confirmExitPanel == null) return;

        confirmExitPanel.transform.DOScale(Vector3.zero, 0.3f)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                confirmExitPanel.SetActive(false);
                ExitPanelActive = false;
                if (mainMenuPanel != null)
                    mainMenuPanel.SetActive(true);
                Time.timeScale = 1f;
            });
    }

    public void OnYesButton()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OnNoButton()
    {
        CloseExitPanel();
    }
    #endregion

    #region Pause Panel Methods
    private void OpenPausePanel()
    {
        if (pausePanel == null) return;

        pausePanel.SetActive(true);
        pausePanel.transform.localScale = Vector3.one * openScale;

        // Deactivate InGamePanel when paused
        if (inGamePanel != null)
            inGamePanel.SetActive(false);

        pausePanel.transform.DOScale(Vector3.one, duration)
            .SetEase(easeType)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                PausePanelActive = true;
                Time.timeScale = 0f;
            });
    }

    private void ClosePausePanel()
    {
        if (pausePanel == null) return;

        pausePanel.transform.DOScale(Vector3.zero, 0.3f)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                pausePanel.SetActive(false);
                PausePanelActive = false;

                // Reactivate InGamePanel when resuming
                if (inGamePanel != null)
                    inGamePanel.SetActive(true);

                Time.timeScale = 1f;
            });
    }

    public void OnResumeButton()
    {
        ClosePausePanel();
    }
    #endregion
    public void home()
    {
        SceneManager.LoadScene(0);
    }
}
