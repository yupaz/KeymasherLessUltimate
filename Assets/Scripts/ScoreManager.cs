using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyElimination enemyElimination;

    [Header("UI References")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private Slider comboBar;

    [Header("Score Settings")]
    [SerializeField] private int pointsPerEnemy = 100;
    [SerializeField] private int multiKillBonus = 50;

    [Header("Combo Settings")]
    [SerializeField] private float comboDuration = 3f;
    [SerializeField] private int killsPerMultiplier = 4;
    [SerializeField] private int maxMultiplier = 6;

    private float comboTimer;

    public int Score { get; private set; }
    public int TotalKills { get; private set; }
    public int ComboKills { get; private set; }
    public int BestMultiplier { get; private set; } = 1;
    public int Multiplier => Mathf.Min(Mathf.Max(1, maxMultiplier), 1 + ComboKills / Mathf.Max(1, killsPerMultiplier));

    public event Action<int> TotalKillsChanged;

    private void OnEnable ()
    {
        if ( enemyElimination != null )
            enemyElimination.EnemiesEliminated += HandleElimination;
    }

    private void OnDisable ()
    {
        if ( enemyElimination != null )
            enemyElimination.EnemiesEliminated -= HandleElimination;
    }

    private void Start ()
    {
        UpdateScoreUI();
        UpdateComboBar();
    }

    private void Update ()
    {
        if ( comboTimer > 0f )
        {
            comboTimer = Mathf.Max(0f, comboTimer - Time.deltaTime);

            if ( comboTimer <= 0f )
                ResetCombo();
        }

        UpdateComboBar();
    }

    private void HandleElimination ( int eliminatedCount )
    {
        if ( eliminatedCount <= 0 ) return;

        TotalKills += eliminatedCount;
        ComboKills += eliminatedCount;
        comboTimer = Mathf.Max(0.01f, comboDuration);
        BestMultiplier = Mathf.Max( BestMultiplier, Multiplier);

        int basePoints = eliminatedCount * pointsPerEnemy;
        int bonusPoints = multiKillBonus * eliminatedCount * (eliminatedCount - 1) / 2;
        int earnedPoints = (basePoints + bonusPoints) * Multiplier;

        Score += earnedPoints;

        UpdateScoreUI();
        UpdateComboBar();

        TotalKillsChanged?.Invoke(TotalKills);
    }

    private void ResetCombo ()
    {
        ComboKills = 0;
        comboTimer = 0f;

        UpdateScoreUI();
    }

    private void UpdateScoreUI ()
    {
        if ( scoreText != null )
            scoreText.text = $"SCORE : {Score:N0}";

        if ( comboText != null )
            comboText.text = $"COMBO ×{Multiplier}";

        if ( killsText != null )
            killsText.text = $"Éliminations : {TotalKills}";
    }

    private void UpdateComboBar ()
    {
        if ( comboBar != null )
        {
            float ratio = Mathf.Clamp01(comboTimer / Mathf.Max(0.01f, comboDuration));

            comboBar.SetValueWithoutNotify(ratio);
        }
    }
}
