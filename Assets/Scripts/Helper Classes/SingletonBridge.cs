using UnityEngine;

/// <summary>
/// Since UI buttons only allow triggering methods in MonoBehaviour scripts that
/// don't use the Singleton pattern, this helper script acts as a bridge between a UI
/// button and a method that wouldn't normally be supported.
/// </summary>
public class SingletonBridge : MonoBehaviour
{
    #region Main Menu Buttons
    public void NewGameFromButton()
    {
        ProgressController.Instance.NewGame();
    }
    
    public void LoadGameFromButton()
    {
        SaveController.LoadGame();
    }

    public void QuitGameFromButton()
    {
        MainMenuHelper.QuitGame();
    }
    #endregion Main Menu Buttons


    #region Pause Menu Buttons
    public void ResumeFromButton()
    {
        //NOTE: Even though this method is named Pause, it will also resume the game if already paused
        GameController.Instance.PauseGame();
    }

    public void ShowControlsMenuFromButton()
    {
        UIController.Instance.ShowControlsMenu();
    }

    public void MainMenuFromButton()
    {
        GameController.Instance.GoToMainMenu();
    }
    #endregion Pause Menu Buttons


    #region Controls Menu Buttons
    public void ControlsMenuBackFromButton()
    {
        UIController.Instance.ShowPauseMenu();
    }
    #endregion Controls Menu Buttons
}
