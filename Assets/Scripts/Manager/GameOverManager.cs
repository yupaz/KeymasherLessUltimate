using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Gameplay References")]
    [SerializeField] private SaturationManager saturationManager;
    [SerializeField] private ScoreManager scoreManager;

    [Header("UI References")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalKillsText;
    [SerializeField] private TMP_Text bestComboText;
    [SerializeField] private TMP_Text survivalTimeText;
    [SerializeField] private TMP_Text finalSaturationText;

    [Header("Buttons")]
    [SerializeField] private Button replayButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private float survivalTime;

    private void Awake ()
    {
        gameOverPanel.SetActive(false);
    }

    private void OnEnable ()
    {
        saturationManager.GameOver += ShowGameOver;

        replayButton.onClick.AddListener(ReplayGame);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void OnDisable ()
    {
        saturationManager.GameOver -= ShowGameOver;

        replayButton.onClick.RemoveListener(ReplayGame);
        mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        quitButton.onClick.RemoveListener(QuitGame);
    }

    private void Update ()
    {
        if ( ! saturationManager.IsGameOver )
            survivalTime += Time.deltaTime;
    }

    private void ShowGameOver ()
    {
        finalScoreText.text = $"FINAL SCORE: {scoreManager.Score:N0}";
        finalKillsText.text = $"Enemies eliminated: {scoreManager.TotalKills}";
        bestComboText.text = $"Best multiplier: ×{scoreManager.BestMultiplier}";
        survivalTimeText.text = $"Survival time: {FormatSurvivalTime()}";

        int saturationPercentage = Mathf.RoundToInt(saturationManager.SaturationRatio * 100f);

        finalSaturationText.text = $"Saturation: {saturationPercentage}%";

        gameOverPanel.SetActive(true);
    }

    private string FormatSurvivalTime ()
    {
        int totalSeconds = Mathf.FloorToInt(survivalTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return $"{minutes:00}:{seconds:00}";
    }

    public void ReplayGame ()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu ()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame ()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
