using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{
    #region Checkpoint Data
        //NOTE: This should be unique for each checkpoint in a given scene
        [field: SerializeField] public string CheckpointID { get; private set; }
        [field: SerializeField] public bool IsActive { get; private set; }
    #endregion
    #region Sprite Data
        [SerializeField] private GameObject _inactiveSprite;
        [SerializeField] private GameObject _activeSprite;
    #endregion

    void Start()
    {
        if(CheckpointID == "")
        {
            Debug.LogWarning("A checkpoint has not been assigned an ID in the inspector");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //If the player hit this checkpoint (not an enemy, etc.)
        if(other.gameObject.name == "Body")
        {
            //If this checkpoint isn't active yet, then activate it
            if(ProgressController.Instance.CurrentCheckpointID != CheckpointID)
            {
                //If another checkpoint was previously active, then deactivate it
                if(ProgressController.Instance.CurrentCheckpointID != "")
                {
                    GameController.Instance.GetCurrentCheckpoint()?.SetActive(false);
                }

                //Save the current checkpoint ID to the Progress Controller
                ProgressController.Instance.CurrentCheckpointID = CheckpointID;

                //Set this checkpoint's sprite to active
                SetActive(true);

                //Auto Save
                SaveController.SaveGame();
            }
        }
    }

    public void SetActive(bool isActive)
    {
        if(isActive)
        {
            //Change to active sprite
            _activeSprite.SetActive(true);
            _inactiveSprite.SetActive(false);

            IsActive = true;
        }
        else
        {
            //Change to inactive sprite
            _activeSprite.SetActive(false);
            _inactiveSprite.SetActive(true);
        }
    }
}
