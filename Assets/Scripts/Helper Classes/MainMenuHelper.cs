using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A very small helper script to accomodate logic specific to the main menu.
/// </summary>
public class MainMenuHelper : MonoBehaviour
{
    void Start()
    {
        if(SceneManager.GetActiveScene().name == "Main Menu")
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    /// <summary>
    /// Ends the game, regardless of whether the game is running through the editor or through a formal build.
    /// </summary>
    public static void QuitGame()
    {
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
