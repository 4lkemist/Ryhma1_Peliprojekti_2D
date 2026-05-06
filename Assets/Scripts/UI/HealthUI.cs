using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ============================================================
// HealthUI.cs — THE single health UI for every scene
//
// PURPOSE:
//   A self-contained UI script that listens to GameManager's
//   OnHealthChanged event and updates a health bar (Image fill
//   or Slider) plus an optional numeric text. Works in every
//   scene as long as a GameManager exists.
//
// HOW TO SET UP (per scene):
//   1. Attach this script to a UI GameObject under your Canvas.
//   2. Assign whichever visual(s) you use:
//        - barRect    + barWidth/barHeight  (legacy width-based bar)
//        - fillImage  (Image with Image Type = Filled)
//        - slider     (UI Slider)
//      Any combination of the three is fine.
//   3. (Optional) Assign healthText for "75 / 100" style display.
//   4. (Optional) Assign healthAnimator to drive the per-HP
//      animator booleans (Is10081, Is8071, ... IsDead, GodModeToggle).
//   5. Done. GameManager pushes updates automatically.
//
// REPLACES:
//   - HealthBarUI.cs      (width-based bar)
//   - HpAnimatorScript.cs (per-HP animator booleans)
//   - Health portion of GameManagerUI.cs
// ============================================================
public class HealthUI : MonoBehaviour
{
    [Header("Width-based bar (legacy HealthBarUI style)")]
    [Tooltip("RectTransform that gets resized horizontally. Leave empty if not used.")]
    [SerializeField] private RectTransform barRect;
    [Tooltip("Full-health width in pixels for the width-based bar.")]
    [SerializeField] private float barWidth = 200f;
    [Tooltip("Height in pixels for the width-based bar.")]
    [SerializeField] private float barHeight = 20f;

    [Header("Image fill bar")]
    [Tooltip("Image with Image Type = Filled. Fill amount is set 0..1.")]
    [SerializeField] private Image fillImage;

    [Header("Slider bar")]
    [Tooltip("UI Slider. Will be driven by current/max health.")]
    [SerializeField] private Slider slider;

    [Header("Optional animator (per-HP states)")]
    [Tooltip("Animator with the Is10081/Is8071/... IsDead booleans.")]
    [SerializeField] private Animator healthAnimator;
    [Tooltip("If true, the animator's GodModeToggle bool is set and HP states are ignored.")]
    [SerializeField] private bool godMode = false;

    [Header("Optional numeric text")]
    [SerializeField] private TextMeshProUGUI healthText;
    [Tooltip("Format string: {0}=current, {1}=max. e.g. \"{0} / {1}\" or \"{0:F0}\".")]
    [SerializeField] private string textFormat = "{0:F0} / {1:F0}";

    [Header("Smoothing")]
    [Tooltip("If > 0, the bar lerps toward the new value over this many seconds.")]
    [SerializeField] private float smoothDuration = 0.15f;

    // HP threshold -> animator bool, descending order.
    // Mirrors HpAnimatorScript.hpStates so existing controllers work unchanged.
    private static readonly (float threshold, string boolName)[] HpStates =
    {
        (81f, "Is10081"),
        (71f, "Is8071"),
        (61f, "Is7061"),
        (51f, "Is6051"),
        (41f, "Is5041"),
        (31f, "Is4031"),
        (21f, "Is3021"),
        (1f,  "Is2001"),
    };

    private float _displayed;   // currently shown value (for smoothing)
    private float _target;      // target value from GameManager
    private float _max = 1f;
    private bool _subscribed;

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void Start()
    {
        // Awake order isn't guaranteed across scenes — retry in Start to be safe.
        TrySubscribe();
        SyncFromGameManager(instant: true);
    }

    private void OnDisable()
    {
        if (_subscribed && GameManager.Instance != null)
        {
            GameManager.Instance.OnHealthChanged -= HandleHealthChanged;
            GameManager.Instance.OnPlayerDied    -= HandlePlayerDied;
        }
        _subscribed = false;
    }

    private void TrySubscribe()
    {
        if (_subscribed || GameManager.Instance == null) return;
        GameManager.Instance.OnHealthChanged += HandleHealthChanged;
        GameManager.Instance.OnPlayerDied    += HandlePlayerDied;
        _subscribed = true;
    }

    private void SyncFromGameManager(bool instant)
    {
        if (GameManager.Instance == null) return;
        _max = Mathf.Max(0.0001f, GameManager.Instance.MaxHealth);
        _target = Mathf.Clamp(GameManager.Instance.CurrentHealth, 0f, _max);
        if (instant) _displayed = _target;
        ApplyToVisuals(_displayed);
        ApplyToAnimator(_target);
    }

    private void HandleHealthChanged(float current, float max)
    {
        _max = Mathf.Max(0.0001f, max);
        _target = Mathf.Clamp(current, 0f, _max);
        if (smoothDuration <= 0f)
        {
            _displayed = _target;
            ApplyToVisuals(_displayed);
        }
        // Animator switches immediately - animation plays in real time anyway.
        ApplyToAnimator(_target);
    }

    private void HandlePlayerDied()
    {
        // Force the bar straight to zero on death even if smoothing is enabled.
        _target = 0f;
        _displayed = 0f;
        ApplyToVisuals(0f);
        ApplyToAnimator(0f);
    }

    // ---------------------------------------------------------
    // Public API (Inspector / animation events / RespawnManager)
    // ---------------------------------------------------------

    // Reset the animator after death. Mirrors HpAnimatorScript.PlayerRespawned().
    public void PlayerRespawned()
    {
        if (healthAnimator == null) return;
        healthAnimator.SetBool("IsDead", false);
        healthAnimator.SetBool("Is10081", true);
    }

    // Toggle god-mode visualisation (animator only - actual invincibility
    // is handled by GameManager / CheatManager).
    public void SetGodMode(bool enabled)
    {
        godMode = enabled;
        ApplyToAnimator(_target);
    }

    private void Update()
    {
        if (smoothDuration <= 0f) return;
        if (Mathf.Approximately(_displayed, _target)) return;

        // Move toward target at a rate that finishes in ~smoothDuration seconds.
        float step = (_max / smoothDuration) * Time.unscaledDeltaTime;
        _displayed = Mathf.MoveTowards(_displayed, _target, step);
        ApplyToVisuals(_displayed);
    }

    private void ApplyToVisuals(float value)
    {
        float pct = Mathf.Clamp01(value / _max);

        if (barRect != null)
            barRect.sizeDelta = new Vector2(pct * barWidth, barHeight);

        if (fillImage != null) fillImage.fillAmount = pct;

        if (slider != null)
        {
            slider.maxValue = _max;
            slider.value = value;
        }

        if (healthText != null)
            healthText.text = string.Format(textFormat, value, _max);
    }

    private void ApplyToAnimator(float hp)
    {
        if (healthAnimator == null) return;

        // Reset every HP-state bool before setting the active one.
        foreach (var s in HpStates)
            healthAnimator.SetBool(s.boolName, false);

        healthAnimator.SetBool("IsDead", false);
        healthAnimator.SetBool("GodModeToggle", godMode);

        if (godMode) return;

        // First threshold the current HP exceeds wins.
        foreach (var s in HpStates)
        {
            if (hp > s.threshold)
            {
                healthAnimator.SetBool(s.boolName, true);
                return;
            }
        }

        healthAnimator.SetBool("IsDead", true);
    }
}
