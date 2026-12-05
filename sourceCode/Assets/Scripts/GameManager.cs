using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gameplay Refs")]
    public BallController ball;
    public PaddleController leftPaddle;
    public PaddleController rightPaddle;

    [Header("UI - Score")]
    public TMP_Text leftScoreText;
    public TMP_Text rightScoreText;

    [Header("UI - Menus")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject howToPlayPanel;
    public GameObject pausePanel;

    [Header("AI Settings UI")]
    public Toggle player2AiToggle;
    public Slider aiDifficultySlider;

    [Header("Settings Values")]
    public bool player2IsAI = true;
    [Range(0f, 1f)]
    public float aiDifficulty = 0.5f;

    private GameObject previousMenuPanel;

    private int leftScore = 0;
    private int rightScore = 0;
    private bool isPaused = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // Αν θες να παραμένει σε αλλαγές σκηνών: DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Default ρυθμίσεις ΜΟΝΟ όταν ξεκινάει το παιχνίδι
        ApplyDefaultSettings();

        // Ενημέρωση UI σύμφωνα με τις τιμές
        ApplySettingsToUI();

        // Αρχικά δείξε το κύριο μενού
        ShowMainMenu();

        UpdateScoreUI();

        PauseGame(true); // σταματά χρόνο μέχρι να πατήσει Παιχνίδι
    }

    private void Update()
    {
        // ESC = Pause / Resume
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (mainMenuPanel.activeSelf) return; // στο main menu αγνόησέ το

            if (pausePanel.activeSelf)
                ResumeFromPause();
            else
                PauseFromGame();
        }
    }

    // ---------- SCORE ----------
    public void GoalScored(bool leftPlayerScored)
    {
        if (leftPlayerScored)
            leftScore++;
        else
            rightScore++;

        UpdateScoreUI();
        ball.ResetBall();
    }

    private void UpdateScoreUI()
    {
        if (leftScoreText != null) leftScoreText.text = leftScore.ToString();
        if (rightScoreText != null) rightScoreText.text = rightScore.ToString();
    }

    // ---------- MENUS / GAME FLOW ----------

    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        PauseGame(false);
        ball.ResetBall();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        pausePanel.SetActive(false);

        previousMenuPanel = null;

        PauseGame(true);
    }

    public void OpenSettings()
    {
        //θυμάται από ποιό menu ήρθε (main ή pause)
        if (pausePanel.activeSelf)
            previousMenuPanel = pausePanel;
        else if (mainMenuPanel.activeSelf)
            previousMenuPanel = mainMenuPanel;
        else
            previousMenuPanel = null;

        // κρύψε το προηγούμενο menu
        if (previousMenuPanel != null)
            previousMenuPanel.SetActive(false);

        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenHowToPlay()
    {
        if (pausePanel.activeSelf)
            previousMenuPanel = pausePanel;
        else if (mainMenuPanel.activeSelf)
            previousMenuPanel = mainMenuPanel;
        else
            previousMenuPanel = null;

        if (previousMenuPanel != null)
            previousMenuPanel.SetActive(false);

        howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
    }

    public void PauseFromGame()
    {
        pausePanel.SetActive(true);
        PauseGame(true);
    }

    public void ResumeFromPause()
    {
        pausePanel.SetActive(false);
        PauseGame(false);
    }

    private void PauseGame(bool pause)
    {
        isPaused = pause;
        Time.timeScale = pause ? 0f : 1f;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // σταματάει το Play Mode
#else
        Application.Quit();   // κλείνει το build της εφαρμογής
#endif
    }

    // ---------- SETTINGS HANDLERS ----------

    public void OnPlayer2AiToggleChanged(bool isAI)
    {
        player2IsAI = isAI;
        if (aiDifficultySlider != null)
            aiDifficultySlider.interactable = isAI;
    }

    public void OnAiDifficultySliderChanged(float value)
    {
        aiDifficulty = value;
    }

    private void ApplySettingsToUI()
    {
        if (player2AiToggle != null)
            player2AiToggle.isOn = player2IsAI;

        if (aiDifficultySlider != null)
        {
            aiDifficultySlider.value = aiDifficulty;
            aiDifficultySlider.interactable = player2IsAI;
        }
    }

    // Default settings ΜΟΝΟ στην αρχή (Start) ή όταν το φωνάξουμε επίτηδες
    private void ApplyDefaultSettings()
    {
        player2IsAI = true;
        aiDifficulty = 0.5f;
    }

    // κουμπί για defaults
    public void RestoreDefaultsFromSettings()
    {
        ApplyDefaultSettings();
        ApplySettingsToUI();
    }

   
    public void BackFromSettings()
    {
        settingsPanel.SetActive(false);
        if (previousMenuPanel != null)
        {
            previousMenuPanel.SetActive(true);
        }
        else
        {
            ShowMainMenu();
        }
    }

    public void BackFromHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        if (previousMenuPanel != null)
        {
            previousMenuPanel.SetActive(true);
        }
        else
        {
            ShowMainMenu();
        }
    }
}
