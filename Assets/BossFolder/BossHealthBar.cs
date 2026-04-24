using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    private Image _image; // Reference to UI Image component (fill-based health bar)

    [SerializeField] private float _timeDrain = 0.25f; // Duration of smooth health decrease
    [SerializeField] private Gradient _healthBarGradient; // Color gradient based on health %

    private float _target = 1f; // Target fill amount (0–1)

    private Coroutine DrainHealthBarCoroutine; // Reference to running coroutine
    private void Start()
    {
        _image = GetComponent<Image>(); // Get Image component from this GameObject
        CheckHealthBarGradientAmount(); // Set initial color based on starting health
    }


    public void UpdateHealthBar(float maxHealth, float currentHealth)
    {
        _target = currentHealth / maxHealth; // Calculate target fill amount (normalized 0–1)

        DrainHealthBarCoroutine = StartCoroutine(DainHealthBar());    // Start smooth transition coroutine

        CheckHealthBarGradientAmount();  // Update color immediately based on new health %
    }

    private IEnumerator DainHealthBar()
    {
        float fillAmount = _image.fillAmount; // Store current fill amount before animation starts

        float elapseTime = 0f;
        while (elapseTime < _timeDrain) // Smoothly interpolate from current value to target value over time
        {
            elapseTime += Time.deltaTime;

            // Lerp from current to target / elapsetime
            _image.fillAmount = Mathf.Lerp(fillAmount, _target, (elapseTime / _timeDrain)); 
            yield return null;
        }
    }

    private void CheckHealthBarGradientAmount()
    {
        _image.color = _healthBarGradient.Evaluate(_target);    // Set color based on current target value using gradient
    }
}
