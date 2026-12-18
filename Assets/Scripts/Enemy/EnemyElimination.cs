using System;
using UnityEngine;

[RequireComponent(typeof(KeyboardInput))]
public class EnemyElimination : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("Elimination Settings")]
    [SerializeField] private float hitAreaWidth = 1.05f;
    [SerializeField] private float hitAreaDepth = 1.05f;

    [Header("Visual Effects")]
    [SerializeField] private GameObject enemyExplosionPrefab;

    [SerializeField] private Vector3 explosionOffset = new Vector3(0f, 0.18f, 0f);

    private KeyboardInput keyboardInput;

    public event Action<int> EnemiesEliminated;

    private void Awake ()
    {
        keyboardInput = GetComponent<KeyboardInput>();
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
        if ( enemySpawner == null ) return;

        int eliminatedCount = 0;

        foreach ( GameObject enemy in enemySpawner.ActiveEnemies )
        {
            if ( enemy == null || ! enemy.activeInHierarchy ) continue;
            if ( IsEnemyOnKey(enemy, key) )
            {
                EliminateEnemy(enemy);

                eliminatedCount++;
            }
        }

        if ( eliminatedCount > 0 )
            EnemiesEliminated?.Invoke(eliminatedCount);
    }

    private bool IsEnemyOnKey ( GameObject enemy, GameObject key )
    {
        Vector3 localPosition = key.transform.InverseTransformPoint(enemy.transform.position);
        Vector2 hitArea = GetHitAreaSize(key);

        bool insideWidth = Mathf.Abs(localPosition.x) <= hitArea.x / 2f;
        bool insideDepth = Mathf.Abs(localPosition.z) <= hitArea.y / 2f;

        return insideWidth && insideDepth;
    }

    private void EliminateEnemy ( GameObject enemy )
    {
        PlayExplosion(enemy.transform.position);

        enemy.SetActive(false);

        Destroy(enemy);
    }

    private void PlayExplosion ( Vector3 position )
    {
        if (enemyExplosionPrefab == null) return;

        Instantiate(enemyExplosionPrefab, position + explosionOffset, Quaternion.identity);
    }

    public Vector2 GetHitAreaSize ( GameObject key )
    {
        float areaBonus = 0f;

        if ( key.TryGetComponent(out KeyDurability durability) )
            areaBonus = durability.HitAreaBonus;

        return new Vector2(hitAreaWidth + areaBonus, hitAreaDepth + areaBonus);
    }
}
