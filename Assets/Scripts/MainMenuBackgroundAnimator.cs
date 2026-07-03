using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Animates the Main Menu background image by controlling the blink
/// parameter on the custom UI/MainMenuBackground shader material.
/// Wind animation is handled entirely in the shader via _Time.
/// Attach this to the Background_Menu GameObject.
/// </summary>
public class MainMenuBackgroundAnimator : MonoBehaviour
{
    [Header("Blink Settings")]
    [Tooltip("Minimum seconds between blinks.")]
    [SerializeField] private float blinkIntervalMin = 2.5f;

    [Tooltip("Maximum seconds between blinks.")]
    [SerializeField] private float blinkIntervalMax = 5.5f;

    [Tooltip("Duration of a single blink (close + open), in seconds.")]
    [SerializeField] private float blinkDuration = 0.15f;

    [Tooltip("Chance (0-1) to perform a double-blink.")]
    [SerializeField, Range(0f, 1f)] private float doubleBlikChance = 0.15f;

    [Tooltip("Pause between blinks in a double-blink, in seconds.")]
    [SerializeField] private float doubleBlikPause = 0.08f;

    // Cached references
    private Material _material;
    private int _blinkPropertyId;

    // Blink state
    private float _nextBlinkTime;
    private bool _isBlinking;
    private float _blinkTimer;
    private bool _isDoubleBlink;
    private int _blinkPhase; // 0 = first blink, 1 = pause, 2 = second blink

    void Start()
    {
        // Get the Image component and create a runtime material instance
        Image image = GetComponent<Image>();
        if (image == null)
        {
            Debug.LogError("MainMenuBackgroundAnimator: No Image component found on " + gameObject.name);
            enabled = false;
            return;
        }

        // Instantiate the material so we don't modify the shared asset
        _material = Instantiate(image.material);
        image.material = _material;

        // Cache the shader property ID for performance
        _blinkPropertyId = Shader.PropertyToID("_Blink");

        // Ensure blink starts at 0
        _material.SetFloat(_blinkPropertyId, 0f);

        // Schedule the first blink
        _nextBlinkTime = Time.time + Random.Range(blinkIntervalMin, blinkIntervalMax);
    }

    void Update()
    {
        if (_material == null) return;

        if (_isBlinking)
        {
            UpdateBlink();
        }
        else if (Time.time >= _nextBlinkTime)
        {
            StartBlink();
        }
    }

    private void StartBlink()
    {
        _isBlinking = true;
        _blinkTimer = 0f;
        _blinkPhase = 0;
        _isDoubleBlink = Random.value < doubleBlikChance;
    }

    private void UpdateBlink()
    {
        _blinkTimer += Time.deltaTime;

        if (_blinkPhase == 0) // First blink
        {
            float t = _blinkTimer / blinkDuration;
            if (t >= 1f)
            {
                // First blink complete
                _material.SetFloat(_blinkPropertyId, 0f);

                if (_isDoubleBlink)
                {
                    // Transition to pause before second blink
                    _blinkPhase = 1;
                    _blinkTimer = 0f;
                }
                else
                {
                    // Done blinking
                    FinishBlink();
                }
            }
            else
            {
                // Smooth sine curve: 0 -> 1 -> 0
                float blinkValue = Mathf.Sin(t * Mathf.PI);
                _material.SetFloat(_blinkPropertyId, blinkValue);
            }
        }
        else if (_blinkPhase == 1) // Pause between double blinks
        {
            if (_blinkTimer >= doubleBlikPause)
            {
                _blinkPhase = 2;
                _blinkTimer = 0f;
            }
        }
        else if (_blinkPhase == 2) // Second blink (slightly faster)
        {
            float secondBlinkDuration = blinkDuration * 0.8f;
            float t = _blinkTimer / secondBlinkDuration;
            if (t >= 1f)
            {
                _material.SetFloat(_blinkPropertyId, 0f);
                FinishBlink();
            }
            else
            {
                float blinkValue = Mathf.Sin(t * Mathf.PI);
                _material.SetFloat(_blinkPropertyId, blinkValue);
            }
        }
    }

    private void FinishBlink()
    {
        _isBlinking = false;
        _nextBlinkTime = Time.time + Random.Range(blinkIntervalMin, blinkIntervalMax);
    }

    void OnDestroy()
    {
        // Clean up the instantiated material to prevent memory leaks
        if (_material != null)
        {
            Destroy(_material);
        }
    }
}
