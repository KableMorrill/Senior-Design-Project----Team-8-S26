using UnityEngine;
using System.IO;

public class SaveController
{
    private static SaveData _saveData = new SaveData();
    private static bool _shouldMovePlayerAfterLoad = false;

    [System.Serializable]
    public struct SaveData
    {
        //Place the structs from all sources of save data here
        public ProgressSaveData ProgressData;
    }

    public static string SaveFileName()
    {
        return Application.persistentDataPath + "/save" + ".save";
    }

    public static void SaveGame()
    {
        //Populate the game's save data from all of its sources
        HandleSaveData();

        //Write the save data to the system's storage
        File.WriteAllText(SaveFileName(), JsonUtility.ToJson(_saveData, true));
    }

    private static void HandleSaveData()
    {
        //Call the save methods from all sources of save data here
        ProgressController.Instance.Save(ref _saveData.ProgressData);
    }

    public static void LoadGame()
    {
        //If the save file does not exist (from manual reset), then don't try to load
        if(!File.Exists(SaveFileName()))
        {
            Debug.LogWarning("Save file does not exist! Cannot load.");
            return;
        }

        //Get the saved content from the system's storage (as JSON)
        string savedContent = File.ReadAllText(SaveFileName());

        //Convert the JSON content back to the local struct
        _saveData = JsonUtility.FromJson<SaveData>(savedContent);

        //Signal that the next loaded scene should place the player at the loaded checkpoint.
        _shouldMovePlayerAfterLoad = true;
        
        //Apply the loaded data to the game
        HandleLoadData();
    }

    /// <summary>
    /// Returns true if the player should be moved after loading a scene, then sets the flag to false.
    /// </summary>
    public static bool ShouldMovePlayerAfterLoad()
    {
        if(!_shouldMovePlayerAfterLoad)
        {
            return false;
        }

        _shouldMovePlayerAfterLoad = false;
        return true;
    }

    private static void HandleLoadData()
    {
        //Load the data back into all of its original sources
        ProgressController.Instance.Load(_saveData.ProgressData);
    }

    public static void DeleteSaveData()
    {
        if(File.Exists(SaveFileName()))
        {
            File.Delete(SaveFileName());
        }
    }
}
