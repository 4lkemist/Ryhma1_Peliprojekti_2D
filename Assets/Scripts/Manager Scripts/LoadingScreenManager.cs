using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ============================================================
// LoadingScreenManager.cs — Async scene loading with progress bar
//
// HOW TO SET UP:
//  1. Open your _MainMenu scene (or whichever is Build Index 0).
//  2. Create an empty GameObject, name it "LoadingScreenManager".
//  3. Attach this script to it.
//  4. Create a Canvas child on it:
//       Canvas → Screen Space - Overlay, Sort Order 999
//       Add a CanvasGroup component to the Canvas root.
//  5. Inside the Canvas, build this UI hierarchy:
//       LoadingCanvas (Canvas + CanvasGroup)
//         └─ Background (Image, black, stretch to fill)
//              └─ BarBackground (Image, e.g. dark grey bar)
//                   └─ BarFill (Image, white/coloured, Image Type = Filled,
//                               Fill Method = Horizontal)
//                        (Optional) LoadingText (TextMeshProUGUI — "Loading…")
//  6. Drag those objects into the Inspector slots below.
//  7. In every other script that loads a scene, replace:
//         SceneManager.LoadScene("SceneName");
//     with:
//         LoadingScreenManager.Instance.LoadScene("SceneName");
//
// NOTES:
//  • The GameObject survives scene transitions via DontDestroyOnLoad.
//  • The overlay fades in before loading and fades out after activation.
//  • allowSceneActivation is held at false until progress reaches 0.9
//    so Unity's internal 10 % "activation" step is included.
// ============================================================
public class LoadingScreenManager : MonoBehaviour
{
    // ── Singleton ────────────────────────────────────────────
    public static LoadingScreenManager Instance { get; private set; }

    // ── Inspector fields ──────────────────────────────────────
    [Header("Loading Screen UI")]
    [Tooltip("Root Canvas GameObject — has a CanvasGroup for fading.")]
    [SerializeField] private GameObject loadingScreen;

    [Tooltip("Image whose fillAmount shows load progress (0–1).")]
    [SerializeField] private Image progressBar;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 0.3f;

    // ── Private state ─────────────────────────────────────────
    private CanvasGroup _canvasGroup;

    // ─────────────────────────────────────────────────────────
    private void Awake()
    {
        // Only one instance — destroy duplicates that appear after reloads.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += (_, _) => Time.timeScale = 1f;

        _canvasGroup = loadingScreen.GetComponent<CanvasGroup>();

        if (loadingScreen == null)
            Debug.LogError("[LoadingScreenManager] loadingScreen is NULL — drag LoadingCanvas into the Inspector slot!");
        else
            Debug.Log("[LoadingScreenManager] Awake OK — loadingScreen: " + loadingScreen.name);

        if (_canvasGroup == null)
            Debug.LogWarning("[LoadingScreenManager] No CanvasGroup found on " + loadingScreen.name + " — fading will be skipped.");

        if (progressBar == null)
            Debug.LogWarning("[LoadingScreenManager] progressBar is NULL — progress bar will not update.");

        // Start hidden
        loadingScreen.SetActive(false);
        if (_canvasGroup != null)
            _canvasGroup.alpha = 0f;
    }

    // ─────────────────────────────────────────────────────────
    // Public API
    // ─────────────────────────────────────────────────────────

    /// <summary>Call instead of SceneManager.LoadScene(name).</summary>
    public void LoadScene(string sceneName)
    {
        Debug.Log("[LoadingScreenManager] LoadScene called — target: " + sceneName);
        StartCoroutine(LoadAsync(sceneName));
    }

    /// <summary>Call instead of SceneManager.LoadScene(buildIndex).</summary>
    public void LoadScene(int buildIndex)
    {
        Debug.Log("[LoadingScreenManager] LoadScene called — build index: " + buildIndex);
        StartCoroutine(LoadAsync(buildIndex));
    }

    // ─────────────────────────────────────────────────────────
    // Internal coroutines
    // ─────────────────────────────────────────────────────────

    private IEnumerator LoadAsync(object sceneTarget)
    {
        Debug.Log("[LoadingScreenManager] LoadAsync started — showing loading screen.");
        Time.timeScale = 1f;

        // 1. Show and fade in the loading screen
        loadingScreen.SetActive(true);
        yield return StartCoroutine(Fade(0f, 1f));
        Debug.Log("[LoadingScreenManager] Fade IN complete.");

        // Reset progress bar
        if (progressBar != null)
            progressBar.fillAmount = 0f;

        // 2. Start loading the scene asynchronously, but don't activate yet
        AsyncOperation operation = sceneTarget is string name
            ? SceneManager.LoadSceneAsync(name)
            : SceneManager.LoadSceneAsync((int)sceneTarget);

        operation.allowSceneActivation = false;

        // 3. Drive the progress bar
        //    Unity reports 0.0–0.9 during load; 1.0 only after activation.
        while (!operation.isDone)
        {
            // Normalise 0–0.9 to 0–1 for the fill bar
            float displayProgress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progressBar != null)
                progressBar.fillAmount = displayProgress;

            // Once Unity says it's ready (progress == 0.9), activate
            if (operation.progress >= 0.9f)
            {
                if (progressBar != null)
                    progressBar.fillAmount = 1f;

                Debug.Log("[LoadingScreenManager] Load ready — activating scene.");

                // Brief pause so the player sees 100 %
                yield return new WaitForSecondsRealtime(0.2f);

                operation.allowSceneActivation = true;
            }

            yield return null;
        }

        // 4. Fade out and hide
        Debug.Log("[LoadingScreenManager] Scene active — fading OUT.");
        yield return StartCoroutine(Fade(1f, 0f));
        loadingScreen.SetActive(false);
        Time.timeScale = 1f;
        Debug.Log("[LoadingScreenManager] Loading screen hidden. Done.");
    }

    private IEnumerator Fade(float from, float to)
    {
        if (_canvasGroup == null) yield break;

        float elapsed = 0f;
        _canvasGroup.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime; // unscaled so it works while paused
            _canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }

        _canvasGroup.alpha = to;
    }
}
