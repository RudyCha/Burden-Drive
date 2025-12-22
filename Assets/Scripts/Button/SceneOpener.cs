using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneOpener : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Type the name of the scene you want to open here.")]
    public string sceneName;

    /// <summary>
    /// Call this method to open the scene specified in the inspector.
    /// </summary>
    public void OpenScene()
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("Scene name is empty! Assign a scene name in the inspector.");
            return;
        }

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"Scene '{sceneName}' cannot be loaded. Make sure it is added to Build Settings.");
        }
    }
}
