using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    [Header("Gameplay References")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private KeyboardGenerator keyboardGenerator;
    [SerializeField] private KeyboardInput keyboardInput;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private SaturationManager saturationManager;

    [Header("UI References")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Transform keyGrid;
    [SerializeField] private Button keyButtonPrefab;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private TMP_Text keyDetailsText;
    [SerializeField] private Button repairButton;
    [SerializeField] private Button durabilityButton;
    [SerializeField] private Button areaButton;
    [SerializeField] private Button skipButton;

    [Header("Reward Settings")]
    [SerializeField] private int killsPerReward = 10;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color32(54, 76, 99, 255);
    [SerializeField] private Color selectedColor = new Color32(0, 137, 156, 255);
    [SerializeField] private Color brokenColor = new Color32(185, 45, 45, 255);

    private const string letters = "AZERTYUIOPQSDFGHJKLMWXCVBN,;:!";

    private readonly Dictionary<char, Button> keyButtons = new();

    private int nextRewardAt;
    private int pendingRewards;

    private char selectedLetter = 'A';

    public bool IsUpgradeOpen { get; private set; }

    private void Awake ()
    {
        killsPerReward = Mathf.Max(1, killsPerReward);

        nextRewardAt = killsPerReward;

        upgradePanel.SetActive(false);
    }

    private void OnEnable ()
    {
        scoreManager.TotalKillsChanged += HandleKillsChanged;
        saturationManager.GameOver += HandleGameOver;
    }

    private void OnDisable ()
    {
        scoreManager.TotalKillsChanged -= HandleKillsChanged;
        saturationManager.GameOver -= HandleGameOver;
    }

    private void Start ()
    {
        GenerateKeyButtons();

        repairButton.onClick.AddListener(RepairSelectedKey);
        durabilityButton.onClick.AddListener(UpgradeSelectedDurability);
        areaButton.onClick.AddListener(UpgradeSelectedArea);
        skipButton.onClick.AddListener(SkipReward);
    }

    private void GenerateKeyButtons ()
    {
        foreach ( char letter in letters )
        {
            Button button = Instantiate(keyButtonPrefab, keyGrid);

            button.name = $"UpgradeKey_{letter}";

            char capturedLetter = letter;

            button.onClick.AddListener(() => SelectKey(capturedLetter));

            keyButtons.Add(letter, button);
        }
    }

    private void HandleKillsChanged ( int totalKills )
    {
        if ( saturationManager.IsGameOver ) return;

        while ( totalKills >= nextRewardAt )
        {
            pendingRewards++;
            nextRewardAt += killsPerReward;
        }

        if ( pendingRewards > 0 && !IsUpgradeOpen )
            OpenUpgradeMenu();
    }

    private void OpenUpgradeMenu ()
    {
        IsUpgradeOpen = true;
        keyboardInput.enabled = false;
        enemySpawner.SetSpawning(false);

        Time.timeScale = 0f;

        upgradePanel.SetActive(true);

        RefreshUI();
    }

    private void CloseUpgradeMenu ()
    {
        IsUpgradeOpen = false;

        upgradePanel.SetActive(false);

        if ( saturationManager.IsGameOver ) return;

        keyboardInput.enabled = true;
        enemySpawner.SetSpawning(true);

        Time.timeScale = 1f;
    }

    private void SelectKey ( char letter )
    {
        selectedLetter = letter;

        RefreshUI();
    }

    private KeyDurability GetKeyDurability ( char letter )
    {
        GameObject key = keyboardGenerator.GetKey(letter);

        if ( key == null ) return null;

        return key.GetComponent<KeyDurability>();
    }

    public void RepairSelectedKey ()
    {
        if ( ! IsUpgradeOpen || pendingRewards <= 0 ) return;

        KeyDurability durability = GetKeyDurability(selectedLetter);

        if (durability == null || !durability.CanRepair) return;

        durability.Repair();

        ConsumeReward();
    }

    public void UpgradeSelectedDurability ()
    {
        if ( ! IsUpgradeOpen || pendingRewards <= 0 ) return;

        KeyDurability durability = GetKeyDurability(selectedLetter);

        if ( durability != null && durability.UpgradeDurability())
            ConsumeReward();
    }

    public void UpgradeSelectedArea ()
    {
        if ( ! IsUpgradeOpen || pendingRewards <= 0 ) return;

        KeyDurability durability = GetKeyDurability(selectedLetter);

        if ( durability != null && durability.UpgradeArea())
            ConsumeReward();
    }

    public void SkipReward ()
    {
        if ( ! IsUpgradeOpen || pendingRewards <= 0 ) return;

        ConsumeReward();
    }

    private void ConsumeReward ()
    {
        pendingRewards--;

        if ( pendingRewards <= 0 )
            CloseUpgradeMenu();
        else
            RefreshUI();
    }

    private void RefreshUI ()
    {
        rewardText.text = $"Récompenses disponibles : {pendingRewards}";

        foreach ( var entry in keyButtons )
        {
            char letter = entry.Key;
            Button button = entry.Value;
            KeyDurability durability = GetKeyDurability(letter);

            button.interactable = durability != null;

            if ( durability == null ) continue;

            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>(true);

            string status = durability.IsBroken
                ? "H.S."
                : $"{durability.CurrentDurability}/"
                + $"{durability.MaxDurability}";

            buttonText.text = $"{letter}\n{status}";

            if ( letter == selectedLetter )
                button.image.color = selectedColor;
            else if ( durability.IsBroken )
                button.image.color = brokenColor;
            else
                button.image.color = normalColor;
        }

        KeyDurability selectedKey = GetKeyDurability(selectedLetter);

        if ( selectedKey == null )
        {
            keyDetailsText.text = "Select an input";

            repairButton.interactable = false;
            durabilityButton.interactable = false;
            areaButton.interactable = false;

            return;
        }

        keyDetailsText.text =
            $"Touche {selectedLetter} | " +
            $"PV : {selectedKey.CurrentDurability}/" +
            $"{selectedKey.MaxDurability}\n" +
            $"Renforcement : {selectedKey.DurabilityLevel} | " +
            $"Extension : {selectedKey.AreaLevel}";

        repairButton.interactable = selectedKey.CanRepair;
        durabilityButton.interactable = selectedKey.CanUpgradeDurability;
        areaButton.interactable = selectedKey.CanUpgradeArea;
    }

    private void HandleGameOver ()
    {
        pendingRewards = 0;

        IsUpgradeOpen = false;
        upgradePanel.SetActive(false);
    }
}
