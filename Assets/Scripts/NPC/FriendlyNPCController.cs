using UnityEngine;

/// <summary>
/// Controller for non-hostile, non-moving NPCs that the player can talk to.
/// Uses a trigger collider for proximity detection and starts dialogue on interact.
/// </summary>
public class FriendlyNPCController : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private DialogueData _dialogueData;

    [Header("Interaction Prompt")]
    [SerializeField] private GameObject _promptObject;

    private bool _playerInRange;
    private bool _dialogueJustEnded;
    private PlayerStateMachine _playerStateMachine;

    private void Start()
    {
        //Cache the player state machine for dialogue state switching
        _playerStateMachine = FindFirstObjectByType<PlayerStateMachine>();

        //Hide prompt on start
        if(_promptObject != null)
        {
            _promptObject.SetActive(false);
        }
    }

    private void Update()
    {
        if(!_playerInRange) return;

        if(DialogueManager.Instance.IsDialogueActive)
        {
            _dialogueJustEnded = true;
            return;
        }

        //Skip the frame dialogue ended to avoid re-triggering on the same F press
        if(_dialogueJustEnded)
        {
            _dialogueJustEnded = false;
            return;
        }

        //Start dialogue when the player presses interact
        if(PlayerInputHandler.InteractWasPressed)
        {
            StartDialogue();
        }
    }

    private void StartDialogue()
    {
        //Hide the prompt
        if(_promptObject != null)
        {
            _promptObject.SetActive(false);
        }

        //Start the dialogue sequence
        DialogueManager.Instance.StartDialogue(_dialogueData);

        //Lock the player into the dialogue state
        if(_playerStateMachine != null)
        {
            _playerStateMachine.SwitchSoloState(new PlayerDialogueState(_playerStateMachine));
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Check the collider's object and its parents for PlayerController
        if(other.GetComponentInParent<PlayerController>() == null) return;

        _playerInRange = true;

        if(_promptObject != null && !DialogueManager.Instance.IsDialogueActive)
        {
            _promptObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.GetComponentInParent<PlayerController>() == null) return;

        _playerInRange = false;

        if(_promptObject != null)
        {
            _promptObject.SetActive(false);
        }
    }
}
