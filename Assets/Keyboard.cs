using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class Keyboard : MonoBehaviour
{
    [Header("Tuþ basma ayarlarý")]
    [SerializeField] private float pressDepth = 0.02f;
    [SerializeField] private float pressDuration = 0.1f;

    [Header("Ses ayarlarý")]
    [SerializeField] private AudioClip keyPressSound;

    private Dictionary<Transform, Vector3> keyOriginalPositions = new Dictionary<Transform, Vector3>();
    private Dictionary<Transform, AudioSource> keyAudioSources = new Dictionary<Transform, AudioSource>();
    private Dictionary<string, Transform> keyNameToTransform = new Dictionary<string, Transform>();

    void Start()
    {
        foreach (Transform key in transform)
        {
            keyOriginalPositions[key] = key.localPosition;
            keyNameToTransform[key.name] = key;

            // AudioSource ekle veya al
            AudioSource src = key.GetComponent<AudioSource>();
            if (src == null)
                src = key.gameObject.AddComponent<AudioSource>();

            src.playOnAwake = false;
            src.spatialBlend = 0f; // 2D ses
            keyAudioSources[key] = src;
        }
    }

    void Update()
    {
        foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            string keyName = KeyCodeToName(key);
            if (keyName == null) continue;

            if (!keyNameToTransform.TryGetValue(keyName, out Transform keyTransform))
                continue;

            // Tuþa ilk basýldýðýnda
            if (Input.GetKeyDown(key))
            {
                PressKeyDown(keyTransform);
            }

            // Tuþ býrakýldýðýnda
            if (Input.GetKeyUp(key))
            {
                ReleaseKey(keyTransform);
            }
        }
    }

    void PressKeyDown(Transform key)
    {
        key.DOKill();

        Vector3 originalPos = keyOriginalPositions[key];
        Vector3 pressedPos = new Vector3(originalPos.x, originalPos.y - pressDepth, originalPos.z);

        // Sesi çal
        if (keyPressSound != null && keyAudioSources.ContainsKey(key))
        {
            AudioSource src = keyAudioSources[key];
            src.pitch = Random.Range(0.9f, 1.1f);
            src.volume = 0.8f;
            src.PlayOneShot(keyPressSound);
        }

        // Tuþu aþaðý indir
        key.DOLocalMove(pressedPos, pressDuration).SetEase(Ease.OutQuad);
    }

    void ReleaseKey(Transform key)
    {
        key.DOKill();
        Vector3 originalPos = keyOriginalPositions[key];

        // Tuþu yukarý kaldýr
        key.DOLocalMove(originalPos, pressDuration).SetEase(Ease.OutQuad);
    }

    string KeyCodeToName(KeyCode key)
    {
        if (key >= KeyCode.A && key <= KeyCode.Z)
            return key.ToString();

        if (key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9)
            return (key - KeyCode.Alpha0).ToString();

        if (key >= KeyCode.Keypad0 && key <= KeyCode.Keypad9)
            return "Num" + (key - KeyCode.Keypad0);

        if (key >= KeyCode.F1 && key <= KeyCode.F12)
            return key.ToString();

        switch (key)
        {
            case KeyCode.UpArrow: return "ArrowUp";
            case KeyCode.DownArrow: return "ArrowDown";
            case KeyCode.LeftArrow: return "ArrowLeft";
            case KeyCode.RightArrow: return "ArrowRight";
        }

        switch (key)
        {
            case KeyCode.Space: return "Space";
            case KeyCode.Return: return "Enter";
            case KeyCode.Backspace: return "Backspace";
            case KeyCode.Tab: return "Tab";
            case KeyCode.CapsLock: return "CapsLock";
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
            case KeyCode.Numlock: return "NumLock";
#else
            case KeyCode.NumLock: return "NumLock";
#endif
            case KeyCode.ScrollLock: return "ScrollLock";
            case KeyCode.PageUp: return "PageUp";
            case KeyCode.PageDown: return "PageDown";
            case KeyCode.Delete: return "Delete";
            case KeyCode.End: return "End";
            case KeyCode.Home: return "Home";
            case KeyCode.Escape: return "Esc";
            case KeyCode.LeftAlt: return "LeftAlt";
            case KeyCode.RightAlt: return "RightAlt";
            case KeyCode.LeftControl: return "LeftCtrl";
            case KeyCode.RightControl: return "RightCtrl";
            case KeyCode.LeftShift: return "LeftShift";
            case KeyCode.RightShift: return "RightShift";
        }

        switch (key)
        {
            case KeyCode.KeypadDivide: return "/";
            case KeyCode.KeypadMultiply: return "*";
            case KeyCode.KeypadMinus: return "-";
            case KeyCode.KeypadPlus: return "+";
            case KeyCode.KeypadEnter: return "Enter";
            case KeyCode.KeypadPeriod: return "NumDot";
        }

        return null;
    }
}
