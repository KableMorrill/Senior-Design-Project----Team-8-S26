using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] string _nextLevelToLoad;
    [SerializeField] bool _isLevelEntry;
    [SerializeField] GameObject ActiveSprite;
    [SerializeField] GameObject InactiveSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //If this is a level end point, then always show the active sprite
        if(!_isLevelEntry)
        {
            SetActiveSprite(true);
        }
        //If this is a level entry point, then only show the active sprite if the level has already been completed
        else
        {
            if(ProgressController.Instance.ClearedLevels.Contains(_nextLevelToLoad))
            {
                SetActiveSprite(true);
            }
            else
            {
                SetActiveSprite(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //If the player collided with this object
        if(other.gameObject.name == "Body")
        {
            //If the next level has not yet been assigned, then return an error
            if(string.IsNullOrEmpty(_nextLevelToLoad))
            {
                Debug.Log("This level end point has not been assigned a next level!");
                return;
            }

            //If entering a level, don't set the current level as cleared
            if(_isLevelEntry)
            {
                GameController.Instance.LevelEnd(_nextLevelToLoad);
            }
            //If exiting a level, set the current level as cleared
            else
            {
                //Set the current level as cleared
                ProgressController.Instance.ClearedCurrentLevel();

                //Load NextLevelToLoad
                GameController.Instance.LevelEnd(_nextLevelToLoad);
            }
        }
    }

    private void SetActiveSprite(bool active)
    {
        //Activate the sprite
        if(active)
        {
            ActiveSprite.SetActive(true);
            InactiveSprite.SetActive(false);
        }
        //Deactivate the sprite
        else
        {
            ActiveSprite.SetActive(false);
            InactiveSprite.SetActive(true);
        }
    }
}
