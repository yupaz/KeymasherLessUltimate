using TMPro;
using UnityEngine;

public class KeyDurability : MonoBehaviour
{
    [Header("Durability Settings")]
    [SerializeField] private int maxDurability = 8;

    [Header("Upgrade Settings")]
    [SerializeField] private int durabilityIncrease = 2;
    [SerializeField] private int maxDurabilityUpgrades = 3;
    [SerializeField] private int maxAreaUpgrades = 3;
    [SerializeField] private float areaIncrease = 0.7f;

    [Header("References")]
    [SerializeField] private Renderer keyRenderer;
    [SerializeField] private TMP_Text durabilityText;

    [Header("Colors")]
    [SerializeField] private Color healthyColor = new Color32(54, 76, 99, 255);
    [SerializeField] private Color damagedColor = new Color32(255, 140, 0, 255);
    [SerializeField] private Color criticalColor = new Color32(185, 45, 45, 255);
    [SerializeField] private Color destroyedColor = new Color32(40, 42, 48, 255);

    private int currentDurability;
    private int durabilityLevel;
    private int areaLevel;

    private MaterialPropertyBlock propertyBlock;

    public int CurrentDurability => currentDurability;
    public int MaxDurability => maxDurability;
    public bool IsBroken => currentDurability <= 0;
    public int DurabilityLevel => durabilityLevel;
    public int AreaLevel => areaLevel;
    public float HitAreaBonus => areaLevel * areaIncrease;
    public bool CanRepair => currentDurability < maxDurability;
    public bool CanUpgradeDurability => durabilityLevel < maxDurabilityUpgrades;
    public bool CanUpgradeArea => areaLevel < maxAreaUpgrades;

    private void Awake ()
    {
        maxDurability = Mathf.Max(1, maxDurability);

        currentDurability = maxDurability;

        propertyBlock = new MaterialPropertyBlock();

        UpdateVisuals();
    }

    public bool TryUse ()
    {
        if ( IsBroken ) return false;

        currentDurability = Mathf.Max(0, currentDurability - 1);

        UpdateVisuals();

        return true;
    }

    public void Repair ()
    {
        currentDurability = maxDurability;

        UpdateVisuals();
    }

    public bool UpgradeDurability ()
    {
        if ( ! CanUpgradeDurability ) return false;

        durabilityLevel++;

        maxDurability += durabilityIncrease;

        currentDurability = Mathf.Min(maxDurability, currentDurability + durabilityIncrease);

        UpdateVisuals();

        return true;
    }

    public bool UpgradeArea ()
    {
        if ( ! CanUpgradeArea ) return false;

        areaLevel++;

        UpdateVisuals();

        return true;
    }

    private Color GetDurabilityColor ()
    {
        if ( IsBroken ) return destroyedColor;

        float ratio = (float)currentDurability / maxDurability;

        if ( ratio > 0.5f )
            return Color.Lerp(damagedColor, healthyColor, (ratio - 0.5f) * 2f);

        return Color.Lerp(criticalColor, damagedColor, ratio * 2f);
    }

    private void UpdateVisuals ()
    {
        if ( keyRenderer != null )
        {
            Color color = GetDurabilityColor();

            propertyBlock.SetColor("_BaseColor", color);
            propertyBlock.SetColor("_Color", color);
            keyRenderer.SetPropertyBlock(propertyBlock);
        }

        if ( durabilityText != null )
            durabilityText.text = IsBroken
                ? "H.S."
                : $"{currentDurability}/{maxDurability}";
    }
}
