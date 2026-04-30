using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    #region Component Data
        public static PlayerInput PlayerInput;
    #endregion

    #region Player Input Data
        public static Vector2 Movement;
        public static bool JumpWasPressed;
        public static bool JumpIsHeld;
        public static bool JumpWasReleased;
        public static bool PauseWasPressed;
        public static bool InteractWasPressed;
        public static bool InteractIsHeld;
        public static bool SaveWasPressed;
        public static bool LoadWasPressed;
        public static bool ResetWasPressed;
    #endregion

    #region Dialogue Input Data
        public static bool NavigateUpPressed;
        public static bool NavigateDownPressed;
    #endregion

    #region Input Actions (Player)
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _playerInteractAction;
        private InputAction _pauseAction;
        private InputAction _saveAction;
        private InputAction _loadAction;
        private InputAction _resetAction;
    #endregion

    #region Input Actions (Dialogue)
        private InputAction _dialogueInteractAction;
        private InputAction _navigateUpAction;
        private InputAction _navigateDownAction;
    #endregion

    private void Awake()
    {
        PlayerInput = GetComponent<PlayerInput>();

        //Player action map
        _moveAction = PlayerInput.actions["Player/Move"];
        _jumpAction = PlayerInput.actions["Player/Jump"];
        _playerInteractAction = PlayerInput.actions["Player/Interact"];
        _pauseAction = PlayerInput.actions["Pause"];
        _saveAction = PlayerInput.actions["Save"];
        _loadAction = PlayerInput.actions["Load"];
        _resetAction = PlayerInput.actions["Reset"];

        //Dialogue action map (starts disabled)
        _dialogueInteractAction = PlayerInput.actions["Dialogue/Interact"];
        _navigateUpAction = PlayerInput.actions["Dialogue/NavigateUp"];
        _navigateDownAction = PlayerInput.actions["Dialogue/NavigateDown"];

        PlayerInput.actions.FindActionMap("Dialogue").Disable();
    }

    private void Update()
    {
        //Player inputs (active when Player action map is enabled)
        Movement = _moveAction.ReadValue<Vector2>();
        JumpWasPressed = _jumpAction.WasPressedThisFrame();
        JumpIsHeld = _jumpAction.IsPressed();
        JumpWasReleased = _jumpAction.WasReleasedThisFrame();

        PauseWasPressed = _pauseAction.WasPressedThisFrame();
        SaveWasPressed = _saveAction.WasPressedThisFrame();
        LoadWasPressed = _loadAction.WasPressedThisFrame();
        ResetWasPressed = _resetAction.WasPressedThisFrame();

        //Interact works in both action maps
        InteractWasPressed = _playerInteractAction.WasPressedThisFrame()
                          || _dialogueInteractAction.WasPressedThisFrame();
        InteractIsHeld = _playerInteractAction.IsPressed()
                      || _dialogueInteractAction.IsPressed();

        //Dialogue navigation (active when Dialogue action map is enabled)
        NavigateUpPressed = _navigateUpAction.WasPressedThisFrame();
        NavigateDownPressed = _navigateDownAction.WasPressedThisFrame();
    }

    /// <summary>
    /// Switch to the Dialogue action map, disabling player movement/jump.
    /// </summary>
    public static void EnableDialogueInput()
    {
        PlayerInput.actions.FindActionMap("Player").Disable();
        PlayerInput.actions.FindActionMap("Dialogue").Enable();
    }

    /// <summary>
    /// Switch back to the Player action map, disabling dialogue navigation.
    /// </summary>
    public static void EnablePlayerInput()
    {
        PlayerInput.actions.FindActionMap("Dialogue").Disable();
        PlayerInput.actions.FindActionMap("Player").Enable();
    }
}
