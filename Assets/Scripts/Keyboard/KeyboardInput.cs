using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(KeyboardGenerator))]
public class KeyboardInput : MonoBehaviour
{
    [Header("Key Animation")]
    [SerializeField] private float pressDepth = 0.15f;
    [SerializeField] private float animationDuration = 0.15f;

    private KeyboardGenerator keyboardGenerator;

    private readonly Dictionary<GameObject, KeyAnimation> animations = new();

    public event Action<char, GameObject> KeyPressed;

    private class KeyAnimation
    {
        public Transform cap;
        public Transform label;
        public Vector3 capPosition;
        public Vector3 labelPosition;
        public Coroutine coroutine;
    }

    private void Awake ()
    {
        keyboardGenerator = GetComponent<KeyboardGenerator>();
    }

#if ENABLE_INPUT_SYSTEM

    private Keyboard activeKeyboard;

    private void OnEnable ()
    {
        activeKeyboard = Keyboard.current;

        if (activeKeyboard != null)
            activeKeyboard.onTextInput += HandleKeyPress;
    }

    private void OnDisable ()
    {
        if ( activeKeyboard != null )
            activeKeyboard.onTextInput -= HandleKeyPress;

        ResetAnimations();
    }

#else

    private void Update ()
    {
        foreach (char letter in Input.inputString)
            HandleKeyPress(letter);
    }

    private void OnDisable ()
    {
        ResetAnimations();
    }

#endif

    private void HandleKeyPress ( char character )
    {
        if ( ! isActiveAndEnabled) return;

        char letter = char.ToUpperInvariant(character);

        GameObject key = keyboardGenerator.GetKey(letter);

        if ( key == null ) return;
        if ( key.TryGetComponent(out KeyDurability durability) )
            if ( ! durability.TryUse() ) return;

        PlayKeyAnimation(key);

        KeyPressed?.Invoke(letter, key);
    }

    private void PlayKeyAnimation ( GameObject key )
    {
        if ( ! animations.TryGetValue(key, out KeyAnimation animation) )
        {
            Transform cap = key.transform.Find("KeyCap");
            TMP_Text text = key.GetComponentInChildren<TMP_Text>();

            if ( cap == null ) return;

            animation = new KeyAnimation
            {
                cap = cap,
                label = text != null ? text.transform : null,
                capPosition = cap.localPosition,
                labelPosition = text != null
                    ? text.transform.localPosition
                    : Vector3.zero
            };

            animations.Add(key, animation);
        }

        if ( animation.coroutine != null )
            StopCoroutine(animation.coroutine);

        animation.coroutine = StartCoroutine(AnimateKey(animation));
    }

    private IEnumerator AnimateKey ( KeyAnimation animation )
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, animationDuration);

        while ( elapsed < duration )
        {
            float progress = elapsed / duration;
            float offset = Mathf.Sin(progress * Mathf.PI) * pressDepth;

            animation.cap.localPosition = animation.capPosition + Vector3.down * offset;

            if ( animation.label != null )
                animation.label.localPosition = animation.labelPosition + Vector3.down * offset;

            elapsed += Time.deltaTime;

            yield return null;
        }

        RestoreKey(animation);

        animation.coroutine = null;
    }

    private void RestoreKey ( KeyAnimation animation )
    {
        animation.cap.localPosition = animation.capPosition;

        if ( animation.label != null )
            animation.label.localPosition = animation.labelPosition;
    }

    private void ResetAnimations ()
    {
        StopAllCoroutines();

        foreach ( KeyAnimation animation in animations.Values )
        {
            RestoreKey(animation);
            animation.coroutine = null;
        }
    }
}
