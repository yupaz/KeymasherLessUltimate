using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeyboardGenerator : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject keyPrefab;

    [Header("Keyboard Settings")]
    [SerializeField] private float keySpacing = 1.15f;
    [SerializeField] private float rowSpacing = 1.2f;

    private readonly string[] keyboardRows =
    {
        "AZERTYUIOP",
        "QSDFGHJKLM",
        "WXCVBN,;:!"
    };

    private readonly Dictionary<char, GameObject> keys = new();

    private void Awake ()
    {
        GenerateKeyboard();
    }

    private void GenerateKeyboard()
    {
        if ( keyPrefab == null )
        {
            Debug.LogError("Key prefab is missing.", this);
            return;
        }

        for ( int row = 0; row < keyboardRows.Length; row++ )
        {
            string letters = keyboardRows[row];

            float rowWidth = (letters.Length - 1) * keySpacing;
            float startX = -rowWidth / 2f;
            float positionZ = ((keyboardRows.Length - 1) / 2f - row) * rowSpacing;

            for ( int column = 0; column < letters.Length; column++ )
            {
                char letter = letters[column];

                Vector3 position = new Vector3(startX + column * keySpacing, 0f, positionZ);

                CreateKey(letter, position);
            }
        }
    }

    private void CreateKey( char letter, Vector3 position )
    {
        GameObject key = Instantiate(keyPrefab, transform);

        key.name = $"Key_{letter}";
        key.transform.localPosition = position;
        key.transform.localRotation = Quaternion.identity;

        TMP_Text keyText = key.GetComponentInChildren<TMP_Text>();

        if ( keyText != null )
            keyText.text = letter.ToString();

        keys.Add(letter, key);
    }

    public GameObject GetKey ( char letter )
    {
        keys.TryGetValue(char.ToUpperInvariant(letter), out GameObject key);

        return key;
    }
}
