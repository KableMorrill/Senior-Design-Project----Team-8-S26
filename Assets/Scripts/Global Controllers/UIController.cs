using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    #region Singleton Pattern
        public static UIController Instance { get; private set; }
    #endregion Singleton Pattern
    #region UI Screen Data
        [SerializeField] public Image[] HealthHeartsFull;
        [SerializeField] public Image[] HealthHeartsEmpty;
        [SerializeField] public GameObject PauseMenu;
        [SerializeField] public GameObject ControlsMenu;
    #endregion UI Screen Data
    #region Fade Data
        Image _fadeScreen;
        public enum FadeState { IDLE, FROM_DARK, TO_DARK }
        public FadeState Fading { get; set; }
        [SerializeField] float _fadeTime = 1.0f;
    #endregion Fade Data

    void Awake()
    {
        //Singleton pattern
        if(Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        //Find all game object dependencies
        /*GameObject _fadeScreenParent = GameObject.Find("Fade Screen");
        if(_fadeScreenParent != null)
        {
            _fadeScreen = _fadeScreenParent.GetComponent<Image>();
        }
        else { Debug.LogWarning("Fade Screen could not be found in the hierarchy!"); }*/

        GameObject HealthHeartsFullParent = GameObject.Find("Health Hearts (Full)");
        if(HealthHeartsFullParent != null)
        {
            HealthHeartsFull = HealthHeartsFullParent.GetComponentsInChildren<Image>();
        }
        else{ Debug.LogWarning("Health Hearts (Full) could not be found in the hierarchy!"); }

        GameObject HealthHeartsEmptyParent = GameObject.Find("Health Hearts (Empty)");
        if(HealthHeartsEmptyParent != null)
        {
            HealthHeartsEmpty = HealthHeartsEmptyParent.GetComponentsInChildren<Image>();
        }
        else{ Debug.LogWarning("Health Hearts (Empty) could not be found in the hierarchy!"); }

        //NOTE: The pause and controls menus are disabled by default, so they need a special method to be found correctly
        PauseMenu = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(g => g.name == "Pause Menu");
        if(PauseMenu == null) { Debug.LogWarning("Pause Menu could not be found in the hierarchy!"); }

        ControlsMenu = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(g => g.name == "Controls Menu");
        if(ControlsMenu == null) { Debug.LogWarning("Controls Menu could not be found in the hierarchy!"); }

        GameObject _fadeScreenParent = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(g => g.name == "Fade Screen");
        if(_fadeScreenParent == null) {Debug.LogWarning("Fade Screen could not be found in the hierarchy!"); }
        else { _fadeScreen = _fadeScreenParent.GetComponent<Image>(); }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Fading = FadeState.FROM_DARK;
        
        //NOTE: To prevent fading in on level start, set the fade screen's opacity to be clear
        //_fadeScreen.color = new Color(_fadeScreen.color.r, _fadeScreen.color.g, _fadeScreen.color.b, 0.0f);
    }

    // Update is called once per frame
    void Update()
    {
        switch(Fading)
        {
            case FadeState.FROM_DARK:
                _fadeScreen.color = new Color(_fadeScreen.color.r, _fadeScreen.color.g, _fadeScreen.color.b,
                                              Mathf.MoveTowards(_fadeScreen.color.a, 0.0f, _fadeTime * Time.deltaTime));
                if(_fadeScreen.color.a.Equals(0.0f))
                { Fading = FadeState.IDLE; }
            break;
            case FadeState.TO_DARK:
                _fadeScreen.color = new Color(_fadeScreen.color.r, _fadeScreen.color.g, _fadeScreen.color.b,
                                              Mathf.MoveTowards(_fadeScreen.color.a, 1.0f, _fadeTime * Time.deltaTime));
                if(_fadeScreen.color.a.Equals(1.0f))
                { Fading = FadeState.IDLE; }
            break;
        }
    }

    public void UpdateHealthUI(int currentHealth)
    {
        for(int i=0; i < HealthHeartsFull.Length; i++)
        {
            if(i < currentHealth)
            {
                HealthHeartsFull[i].enabled = true;
                HealthHeartsEmpty[i].enabled = false;
            }
            else
            {
                HealthHeartsFull[i].enabled = false;
                HealthHeartsEmpty[i].enabled = true;
            }
        }
    }

    #region Pause/Controls Menus
    /// <summary>
    /// Show the pause menu, and hide any other menus.
    /// </summary>
    public void ShowPauseMenu()
    {
        PauseMenu.SetActive(true);
        ControlsMenu.SetActive(false);
    }

    /// <summary>
    /// Show the controls menu, and hide any other menus.
    /// </summary>
    public void ShowControlsMenu()
    {
        ControlsMenu.SetActive(true);
        PauseMenu.SetActive(false);
    }

    /// <summary>
    /// Hide both the pause and controls menus.
    /// </summary>
    public void HideAllMenus()
    {
        PauseMenu.SetActive(false);
        ControlsMenu.SetActive(false);
    }
    #endregion Pause/Controls Menus
}
