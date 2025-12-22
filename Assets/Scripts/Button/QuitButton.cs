using UnityEngine;

public class QuitButton : MonoBehaviour
{
    // Method to quit the game
    public void QuitGame()
    {
        Debug.Log("Game is quitting..."); // This will only appear in the Unity Editor
        Application.Quit(); // Quits the game application
    }
}
