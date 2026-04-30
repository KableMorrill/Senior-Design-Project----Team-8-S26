using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;


public class ProgressController : MonoBehaviour
{
    #region Singleton Pattern
        public static ProgressController Instance { get; private set; }
    #endregion
    #region Progress Data
        [field: SerializeField] public string CurrentScene { get; set; }
        [field: SerializeField] public string CurrentCheckpointID { get; set; } = "";
        [field: SerializeField] public List<string> ClearedLevels { get; private set; }
    #endregion
    #region New Game Data
        [SerializeField] private string _firstLevel;
    #endregion

    void Awake()
    {
        //Enforce Singleton pattern
        if(Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;

            //NOTE: This controller must persist across scenes
            DontDestroyOnLoad(gameObject);
        }
    }

    /// <summary>
    /// Adds the current level to the list of cleared levels if it has not already been added.
    /// </summary>
    public void ClearedCurrentLevel()
    {
        if(!ClearedLevels.Contains(CurrentScene))
        {
            ClearedLevels.Add(CurrentScene);
        }
    }

    #region Save and Load
    public void Save(ref ProgressSaveData data)
    {
        data.Scene = CurrentScene;
        data.Checkpoint = CurrentCheckpointID;
        data.ClearedLevels = ClearedLevels;
    }

    /// <summary>
    /// Load the level and checkpoint from saved data
    /// </summary>
    public void Load(ProgressSaveData data)
    {
        CurrentScene = data.Scene;
        CurrentCheckpointID = data.Checkpoint;
        ClearedLevels = data.ClearedLevels;

        //If no scene was loaded (edge case), then fall back to starting a new game
        if(string.IsNullOrEmpty(CurrentScene))
        {
            Debug.LogWarning("Empty save file found! Restarting progress.");
            NewGame();
            return;
        }

        //Load the corresponding scene
        SceneManager.LoadScene(CurrentScene);
    }
    #endregion Save and Load

    /// <summary>
    /// Clear all save data, then load the first level
    /// </summary>
    public void NewGame()
    {
        SaveController.DeleteSaveData();

        //"Re-initialize" this class with default values
        CurrentScene = _firstLevel;
        CurrentCheckpointID = "";
        ClearedLevels = new List<string>();

        SceneManager.LoadScene(_firstLevel);
    }
}

[System.Serializable]
public struct ProgressSaveData
{
    public string Scene;
    public string Checkpoint;
    public List<string> ClearedLevels;
}
