using TMPro;
using UnityEngine;

public class KeyDurability : MonoBehaviour
{
    [Header("Durability Settings")]
    [SerializeField] private int maxDurability = 8;

    [Header("References")]
    [SerializeField] private Renderer keyRenderer;
    [SerializeField] private TMP_Text durabilityText;

    [Header("Colors")]
    [SerializeField] private Color healthyColor = new Color32(54, 76, 99, 255);
    [SerializeField] private Color damagedColor = new Color32(255, 140, 0, 255);
    [SerializeField] private Color criticalColor = new Color32(185, 45, 45, 255);
    [SerializeField] private Color destroyedColor = new Color32(40, 42, 48, 255);

    private int currentDurability;
    private MaterialPropertyBlock propertyBlock;

    public int CurrentDurability => currentDurability;
    public int MaxDurability => maxDurability;
    public bool IsBroken => currentDurability <= 0;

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

            keyRenderer.GetPropertyBlock(propertyBlock);

            propertyBlock.SetColor("_BaseColor", color);
            propertyBlock.SetColor("_Color", color);

            keyRenderer.SetPropertyBlock(propertyBlock);
        }

        if ( durabilityText != null )
        {
            durabilityText.text = IsBroken
                ? "H.S."
                : $"{currentDurability}/{maxDurability}";
        }
    }
}
