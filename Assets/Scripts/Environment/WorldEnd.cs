using UnityEngine;

public class WorldEnd : MonoBehaviour
{
    [SerializeField] string _nextWorldToLoad;
    [SerializeField] string[] _levelRequirements;
    [SerializeField] GameObject ActiveSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Activate or deactivate the sprite depending on whether all required levels have been passed
        if(RequiredLevelsPassed())
        {
            SetActiveSprite(true);
        }
        else
        {
            SetActiveSprite(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //If the player collided with this object
        if(other.gameObject.name == "Body")
        {
            //Check each level requirement
            if(!RequiredLevelsPassed())
            {
                Debug.Log("Not all level requirements have been met!");
                return;
            }

            //If the next world has not yet been assigned, then return an error
            if(string.IsNullOrEmpty(_nextWorldToLoad))
            {
                Debug.Log("This world end point has not been assigned a next world!");
                return;
            }

            //If all level requirements have been met, go to the next world
            GameController.Instance.LevelEnd(_nextWorldToLoad);
        }
    }

    private bool RequiredLevelsPassed()
    {
        //Check each level requirement
        foreach(string level in _levelRequirements)
        {
            //If any required level has not been passed, don't allow traveling to the next world
            if(!ProgressController.Instance.ClearedLevels.Contains(level))
            {                
                return false;
            }
        }

        //If all required levels were found in the list of cleared levels, then return true
        return true;
    }

    private void SetActiveSprite(bool active)
    {
        //Activate the sprite
        if(active)
        {
            ActiveSprite.SetActive(true);
            //InactiveSprite.SetActive(false);
        }
        else
        {
            ActiveSprite.SetActive(false);
            //InactiveSprite.SetActive(false);
        }
    }
}
