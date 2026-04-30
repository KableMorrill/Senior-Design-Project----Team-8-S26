using UnityEngine;

public class DebugStats : MonoBehaviour
{
    #region Singleton Pattern
        public static DebugStats Instance { get; private set; }
    #endregion Singleton Pattern
    #region Displayed Debug Data
        [SerializeField] public string CurrentParentState;
        [SerializeField] public string CurrentChildState;
    #endregion

    void Awake()
    {
        //Activate Singleton
        if(Instance != null && Instance != this)
        {   //If a different DebugStats instance already exists, destroy this one
            Destroy(this);
        }
        else
        {   //Else, this is the first DebugStats instance
            Instance = this;
        }
    }

    private void OnGUI()
    {
        /*NOTE: Removed debug GUI for final build
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(10, 160, 1200, 50), $"Current Parent State: {CurrentParentState}");
        GUI.Label(new Rect(10, 200, 1200, 50), $"Current Child State: {CurrentChildState}");
        */
    }
}
