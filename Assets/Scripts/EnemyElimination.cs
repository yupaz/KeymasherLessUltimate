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

        float areaBonus = 0f;

        if ( key.TryGetComponent(out KeyDurability durability) )
            areaBonus = durability.HitAreaBonus;

        float finalWidth = hitAreaWidth + areaBonus;
        float finalDepth = hitAreaDepth + areaBonus;

        bool insideWidth = Mathf.Abs(localPosition.x) <= finalWidth / 2f;
        bool insideDepth = Mathf.Abs(localPosition.z) <= finalDepth / 2f;

        return insideWidth && insideDepth;
    }

    private void EliminateEnemy ( GameObject enemy )
    {
        enemy.SetActive(false);

        Destroy(enemy);
    }
}
