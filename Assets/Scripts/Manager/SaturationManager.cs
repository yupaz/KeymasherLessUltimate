using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaturationManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private KeyboardInput keyboardInput;
    [SerializeField] private Slider saturationBar;
    [SerializeField] private Image saturationFill;
    [SerializeField] private TMP_Text saturationText;

    [Header("Saturation Settings")]
    [SerializeField] private int maxSaturation = 45;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color32(0, 190, 216, 255);

    [SerializeField] private Color warningColor = new Color32(236, 154, 39, 255);

    [SerializeField] private Color criticalColor = new Color32(237, 68, 68, 255);

    public int CurrentSaturation { get; private set; }
    public bool IsGameOver { get; private set; }

    public float SaturationRatio => Mathf.Clamp01((float)CurrentSaturation / Mathf.Max(1, maxSaturation));

    public event Action GameOver;

    private void Start ()
    {
        Time.timeScale = 1f;

        UpdateSaturationUI();
    }

    private void LateUpdate ()
    {
        if ( IsGameOver || enemySpawner == null ) return;

        CurrentSaturation = CountActiveEnemies();

        UpdateSaturationUI();

        if ( CurrentSaturation >= maxSaturation )
            TriggerGameOver();
    }

    private int CountActiveEnemies ()
    {
        int count = 0;

        foreach ( GameObject enemy in enemySpawner.ActiveEnemies )
        {
            if ( enemy != null && enemy.activeInHierarchy )
                count++;
        }

        return count;
    }

    private void UpdateSaturationUI ()
    {
        float ratio = SaturationRatio;

        if ( saturationBar != null )
            saturationBar.SetValueWithoutNotify(ratio);

        if ( saturationFill != null )
            saturationFill.color = GetSaturationColor(ratio);

        if ( saturationText != null )
        {
            int percentage = Mathf.RoundToInt(ratio * 100f);

            saturationText.text = $"SATURATION : {percentage}% - " + $"{CurrentSaturation}/{maxSaturation}";
        }
    }

    private Color GetSaturationColor ( float ratio )
    {
        if ( ratio >= 0.8f ) return criticalColor;
        if ( ratio >= 0.5f ) return warningColor;

        return normalColor;
    }

    private void TriggerGameOver ()
    {
        IsGameOver = true;

        enemySpawner.SetSpawning(false);

        if ( keyboardInput != null )
            keyboardInput.enabled = false;

        if ( saturationText != null )
            saturationText.text = "SATURATION MAXIMALE - PERDU !";

        Time.timeScale = 0f;

        GameOver?.Invoke();
    }

    private void OnDestroy ()
    {
        if ( IsGameOver )
            Time.timeScale = 1f;
    }
}
