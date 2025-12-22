using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance;

    [Header("Configuration")]
    [Tooltip("The Animator component on your UI Panel/Image")]
    public Animator transitionAnimator;
    
    [Tooltip("How long to wait for the animation to finish before loading the scene")]
    public float transitionTime = 1f;

    // Animator Parameter names
    private const string TRIGGER_Start = "Start"; // Play 'Exit Scene' animation (Fade to Black)
    private const string TRIGGER_End = "End";     // Play 'Enter Scene' animation (Fade to Clear)

    private void Awake()
    {
        // Singleton Pattern: Ensures only one TransitionManager exists and persists across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Call this function from any script to switch scenes with a transition.
    /// </summary>
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadLevelSequence(sceneName));
    }

    private IEnumerator LoadLevelSequence(string sceneName)
    {
        // 1. Pause the game physics/logic so the player can't move during transition
        Time.timeScale = 0f;

        // 2. Play the "Fade Out" / "Cover Screen" animation
        // Ensure your Animator component Update Mode is set to "Unscaled Time" in the Inspector!
        if (transitionAnimator != null)
        {
            transitionAnimator.SetTrigger(TRIGGER_Start);
        }

        // 3. Wait for the animation to finish (using Realtime since timeScale is 0)
        yield return new WaitForSecondsRealtime(transitionTime);

        // 4. Load the Scene
        SceneManager.LoadScene(sceneName);

        // 5. Play the "Fade In" / "Reveal Screen" animation
        if (transitionAnimator != null)
        {
            transitionAnimator.SetTrigger(TRIGGER_End);
        }

        // 6. Optional: Wait a moment before unpausing, or unpause immediately
        // yield return new WaitForSecondsRealtime(1f); 

        // 7. Unpause the game
        Time.timeScale = 1f;
    }
}