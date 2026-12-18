using System.Collections;
using UnityEngine;

[RequireComponent(typeof(KeyboardInput))]
[RequireComponent(typeof(EnemyElimination))]
public class KeyImpactEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Material impactMaterial;

    [Header("Impact Settings")]
    [SerializeField] private float effectDuration = 0.3f;
    [SerializeField] private float expansionDuration = 0.10f;
    [SerializeField] private float lineWidth = 0.065f;
    [SerializeField] private float heightOffset = 0.52f;

    [Header("Colors")]
    [SerializeField] private Color impactColor = new Color32(0, 217, 255, 255);

    private KeyboardInput keyboardInput;
    private EnemyElimination enemyElimination;

    private static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int colorId = Shader.PropertyToID("_Color");

    private void Awake ()
    {
        keyboardInput = GetComponent<KeyboardInput>();
        enemyElimination = GetComponent<EnemyElimination>();
    }

    private void OnEnable ()
    {
        keyboardInput.KeyPressed += HandleKeyPressed;
    }

    private void OnDisable ()
    {
        keyboardInput.KeyPressed -= HandleKeyPressed;
    }

    private void HandleKeyPressed ( char letter, GameObject key )
    {
        if ( impactMaterial == null || key == null ) return;

        Vector2 hitArea = enemyElimination.GetHitAreaSize(key);

        Color keyColor = impactColor;

        if ( key.TryGetComponent(out KeyDurability durability) )
            keyColor = durability.GetDurabilityColor();

        GameObject impactObject = new GameObject($"KeyImpact_{letter}");

        impactObject.transform.SetParent(key.transform, false);
        impactObject.transform.localPosition = new Vector3(0f, heightOffset, 0f);

        LineRenderer line = impactObject.AddComponent<LineRenderer>();

        ConfigureLine(line);

        MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

        ApplyColor(line, propertyBlock, keyColor);

        StartCoroutine(AnimateImpact(line, hitArea, keyColor, propertyBlock));
    }

    private void ConfigureLine ( LineRenderer line )
    {
        line.sharedMaterial = impactMaterial;
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 4;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.startColor = Color.white;
        line.endColor = Color.white;
        line.numCornerVertices = 2;
        line.numCapVertices = 2;
        line.alignment = LineAlignment.View;
    }

    private void ApplyColor ( LineRenderer line, MaterialPropertyBlock propertyBlock, Color color )
    {
        propertyBlock.SetColor(baseColorId, color);
        propertyBlock.SetColor(colorId, color);

        line.SetPropertyBlock(propertyBlock);
    }

    private IEnumerator AnimateImpact ( LineRenderer line, Vector2 hitArea, Color color, MaterialPropertyBlock propertyBlock )
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, effectDuration);
        float expansionTime = Mathf.Clamp(expansionDuration, 0.01f, duration);

        while ( elapsed < duration && line != null )
        {
            float expansion = Mathf.Clamp01(elapsed / expansionTime);
            float scale = Mathf.Lerp(0.25f, 1f, expansion);

            UpdateRectangle(line, hitArea.x * scale, hitArea.y * scale);

            float fadeProgress = Mathf.Clamp01((elapsed - expansionTime) / Mathf.Max(0.01f, duration - expansionTime));
            float alpha = 1f - fadeProgress;

            Color currentColor = color;

            currentColor.a *= alpha;

            ApplyColor(line, propertyBlock, currentColor);

            line.startWidth = lineWidth * alpha;
            line.endWidth = lineWidth * alpha;

            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        if ( line != null )
            Destroy(line.gameObject);
    }

    private void UpdateRectangle ( LineRenderer line, float width, float depth )
    {
        float halfWidth = width / 2f;
        float halfDepth = depth / 2f;

        line.SetPosition(0, new Vector3(-halfWidth, 0f, -halfDepth));
        line.SetPosition(1, new Vector3(-halfWidth, 0f, halfDepth));
        line.SetPosition(2, new Vector3(halfWidth, 0f, halfDepth));
        line.SetPosition(3, new Vector3(halfWidth, 0f, -halfDepth));
    }
}
