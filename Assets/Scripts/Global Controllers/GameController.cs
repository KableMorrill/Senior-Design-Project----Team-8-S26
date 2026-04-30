using UnityEngine;
using System.Collections;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public class GameController : MonoBehaviour
{
    #region Singleton Pattern
        public static GameController Instance { get; private set; }
    #endregion Singleton Pattern
    #region Restart Data
        [SerializeField] Vector2 _startPosition;
        [SerializeField] Health _health;
    #endregion Restart Data
    #region Respawn Data
        public GameObject Player { get; private set; }
        public Vector2 RespawnPosition { get; set; } = Vector2.zero;
        [SerializeField] Vector2 _respawnOffset;
        [SerializeField] float _respawnTime = 2.0f;
    #endregion Respawn Data
    #region Checkpoint Data
        [field: SerializeField] public GameObject[] Checkpoints { get; private set; }
    #endregion Checkpoint Data
    #region Level End Data
        [SerializeField] float _levelEndTime = 2.0f;
        [SerializeField] string _nextWorldToLoad;
    #endregion Level End Data
    #region Pause Data
        [SerializeField] public bool GameIsPaused;
    #endregion Pause Data


    void Awake()
    {
        //Enforce Singleton pattern
        if(Instance != null && Instance != this)
        { Destroy(this); }
        else
        { Instance = this; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Make sure the game is unpaused
        UnpauseGame();

        //Hide the cursor in Play Mode (press Esc to show)
        Cursor.visible = false;

        //Lock the cursor location to the center of the screen
        Cursor.lockState = CursorLockMode.Locked;

        //Upon loading the current scene, populate relevant properties
        Player = GameObject.FindGameObjectWithTag("Player");
        _startPosition = Player.transform.position;
        RespawnPosition = _startPosition;
        
        _health = Player.GetComponent<Health>();
        Checkpoints = GameObject.FindGameObjectsWithTag("Checkpoint");

        //When a save is loaded, place the player at the saved checkpoint in this scene.
        if(SaveController.ShouldMovePlayerAfterLoad())
        {
            PlacePlayerAtLoadedCheckpoint();
        }

        //Auto Save
        Debug.Log("Saving Progress (From Level Start)");
        SaveController.SaveGame();
    }

    void Update()
    {
        if(PlayerInputHandler.PauseWasPressed)
        {
            PauseGame();
        }

        //Allow manual saving/loading/resetting for demo purposes
        if(PlayerInputHandler.SaveWasPressed)
        {
            Debug.Log("Saving Progress");

            SaveController.SaveGame();
        }
        if(PlayerInputHandler.LoadWasPressed)
        {
            Debug.Log("Loading Progress");

            SaveController.LoadGame();
        }
        if(PlayerInputHandler.ResetWasPressed)
        {
            Debug.Log("Deleting Save Data");

            SaveController.DeleteSaveData();
        }
    }


    #region Checkpoint System
    /// <summary>
    /// Restart the level from the beginning, ignoring checkpoints.
    /// </summary>
    public void Restart()
    {
        StartCoroutine(RestartCoroutine());
    }

    IEnumerator RestartCoroutine()
    {
        Player.SetActive(false);
        UIController.Instance.Fading = UIController.FadeState.TO_DARK;
        yield return new WaitForSeconds(_respawnTime);
        Player.transform.position = _startPosition;
        _health.HealthReset();
        _health.UIUpdate();
        Player.SetActive(true);
        UIController.Instance.Fading = UIController.FadeState.FROM_DARK;
    }

    /// <summary>
    /// Restart from the last checkpoint.
    /// </summary>
    public void Respawn()
    {
        StartCoroutine(RespawnCoroutine());
    }

    IEnumerator RespawnCoroutine()
    {
        //Temporarily set the player to inactive, fade to black, and wait for a delay
        UIController.Instance.Fading = UIController.FadeState.TO_DARK;
        Player.SetActive(false);
        yield return new WaitForSeconds(_respawnTime/2);

        //Place the inactive player at the last checkpoint (if one has been reached in the current level)
        if(ProgressController.Instance.CurrentCheckpointID == "")
        {
            Player.transform.position = _startPosition;
        }
        else
        {
            Vector2 newPlayerPosition = GetCurrentCheckpoint().gameObject.transform.position;
            Player.transform.position = newPlayerPosition + _respawnOffset;
        }

        //Reactivate the player, and fade back in
        yield return new WaitForSeconds(_respawnTime/2);
        _health.HealthReset();
        _health.UIUpdate();
        Player.SetActive(true);
        UIController.Instance.Fading = UIController.FadeState.FROM_DARK;
    }

    /// <summary>
    /// Returns the current checkpoint specified in the ProgressController
    /// </summary>
    public Checkpoint GetCurrentCheckpoint()
    {
        string ID = ProgressController.Instance.CurrentCheckpointID;

        foreach(GameObject c in Checkpoints)
        {
            if(c.GetComponent<Checkpoint>().CheckpointID == ID)
            {
                return c.GetComponent<Checkpoint>();
            }
        }

        //If this point is reached, then the checkpoint was not found
        Debug.LogError($"Could not find checkpoint with ID: {ID}");
        return null;
    }

    /// <summary>
    /// Searches all checkpoints in the level, and returns the one with the corresponding ID.
    /// </summary>
    public Checkpoint GetCheckpointFromID(string ID)
    {
        foreach(GameObject c in Checkpoints)
        {
            if(c.GetComponent<Checkpoint>().CheckpointID == ID)
            {
                return c.GetComponent<Checkpoint>();
            }
        }

        //If this point is reached, then the checkpoint was not found
        Debug.LogError($"Could not find checkpoint with ID: {ID}");
        return null;
    }

    /// <summary>
    /// Places the player at the loaded checkpoint from ProgressController when available.
    /// Falls back to start position if no checkpoint was saved or if the ID is invalid.
    /// </summary>
    private void PlacePlayerAtLoadedCheckpoint()
    {
        string checkpointID = ProgressController.Instance.CurrentCheckpointID;

        if(string.IsNullOrEmpty(checkpointID))
        {
            Player.transform.position = _startPosition;
            return;
        }

        Checkpoint checkpoint = GetCheckpointFromID(checkpointID);
        if(checkpoint == null)
        {
            Debug.LogWarning($"Loaded checkpoint '{checkpointID}' was not found in scene '{SceneManager.GetActiveScene().name}'. Falling back to start position.");
            Player.transform.position = _startPosition;
            return;
        }

        Vector2 loadedCheckpointPosition = checkpoint.transform.position;
        Player.transform.position = loadedCheckpointPosition + _respawnOffset;

        //Reset all checkpoints except for the current one
        foreach(GameObject checkpointObject in Checkpoints)
        {
            string checkID = checkpointObject.GetComponent<Checkpoint>().CheckpointID;

            if(checkID == checkpointID)
            {
                GetCheckpointFromID(checkID).SetActive(true);
            }
            else
            {
                GetCheckpointFromID(checkID).SetActive(false);
            }
        }
    }
    #endregion Checkpoint System


    #region Level Transition System
    /// <summary>
    /// Go to a chosen level
    /// </summary>
    public void LevelEnd(string nextLevelToLoad)
    {
        StartCoroutine(LevelEndCoroutine(nextLevelToLoad));
    }

    IEnumerator LevelEndCoroutine(string nextLevelToLoad)
    {
        UIController.Instance.Fading = UIController.FadeState.TO_DARK;

        yield return new WaitForSeconds(_levelEndTime);

        //Clear the checkpoint from this level, and set the name of the next level
        ProgressController.Instance.CurrentCheckpointID = "";
        ProgressController.Instance.CurrentScene = nextLevelToLoad;

        //Load the next level
        SceneManager.LoadScene(nextLevelToLoad);
    }

    /// <summary>
    /// Go to the next level specified in this object
    /// </summary>
    public void LevelEnd()
    {
        StartCoroutine(LevelEndCoroutine());
    }

    IEnumerator LevelEndCoroutine()
    {
        UIController.Instance.Fading = UIController.FadeState.TO_DARK;

        yield return new WaitForSeconds(_levelEndTime);

        //NOTE: This logic was moved from ProgressController to prevent an issue where save data would be overridden when loading scenes
        //Set the current checkpoint and level name of the next scene
        ProgressController.Instance.CurrentCheckpointID = "";
        ProgressController.Instance.CurrentScene = _nextWorldToLoad;

        SceneManager.LoadScene(_nextWorldToLoad);
    }
    #endregion Level System


    #region Pause Menu Logic
    /// <summary>
    /// When the pause button is pressed, freeze time and show the pause menu, then resume when the pause button is pressed again.
    /// </summary>
    public void PauseGame()
    {
        //If the game is not already paused, then pause
        if(!GameIsPaused)
        {
            UIController.Instance.ShowPauseMenu();
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            GameIsPaused = true;
        }
        //Else we are already paused, so unpause
        else
        {
            UIController.Instance.HideAllMenus();
            Time.timeScale = 1f;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            GameIsPaused = false;
        }
    }

    /// <summary>
    /// Go back to the main menu (typically called from a button)
    /// </summary>
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
    #endregion Pause Menu Logic

    #region Helper Methods
    /// <summary>
    /// Unconditionally unpause the game. Used to make sure game is unpaused when starting a level.
    /// </summary>
    private void UnpauseGame()
    {
        UIController.Instance.HideAllMenus();
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        GameIsPaused = false;
    }
    #endregion Helper Methods
}