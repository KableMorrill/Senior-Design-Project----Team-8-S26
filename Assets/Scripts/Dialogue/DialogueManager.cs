using UnityEngine;

/// <summary>
/// Singleton that orchestrates dialogue flow: typewriter text, page advancement, and branching choices.
/// </summary>
public class DialogueManager : MonoBehaviour
{
    #region Singleton
        public static DialogueManager Instance { get; private set; }
    #endregion

    [Header("UI Reference")]
    [SerializeField] private DialogueUI _dialogueUI;

    [Header("Settings")]
    [SerializeField] [Range(1f, 10f)] private float _fastForwardMultiplier = 3f;

    public bool IsDialogueActive { get; private set; }

    private DialogueData _currentData;
    private int _currentNodeIndex;
    private bool _isTyping;
    private float _typeTimer;
    private int _displayedCharCount;
    private bool _choicesVisible;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Begin a dialogue sequence. Called by FriendlyNPCController.
    /// </summary>
    public void StartDialogue(DialogueData data)
    {
        if(IsDialogueActive) return;

        _currentData = data;
        IsDialogueActive = true;

        AdvanceToNode(0);
    }

    private void Update()
    {
        if(!IsDialogueActive) return;

        DialogueNode node = _currentData.Nodes[_currentNodeIndex];

        if(_isTyping)
        {
            HandleTyping(node);
        }
        else if(_choicesVisible)
        {
            HandleChoiceNavigation(node);
        }
        else
        {
            //Waiting for player to press interact to advance
            if(PlayerInputHandler.InteractWasPressed)
            {
                AdvanceToNode(node.NextNodeIndex);
            }
        }
    }

    private void HandleTyping(DialogueNode node)
    {
        float speed = node.TextSpeed;

        //Fast-forward while holding the interact button
        if(PlayerInputHandler.InteractIsHeld)
        {
            speed *= _fastForwardMultiplier;
        }

        _typeTimer += Time.deltaTime * speed;
        _displayedCharCount = Mathf.Min((int)_typeTimer, node.Text.Length);
        _dialogueUI.SetVisibleCharacters(_displayedCharCount);

        //Check if typing is complete
        if(_displayedCharCount >= node.Text.Length)
        {
            _isTyping = false;
            OnTypingComplete(node);
        }
    }

    private void OnTypingComplete(DialogueNode node)
    {
        if(node.Choices != null && node.Choices.Length > 0)
        {
            _choicesVisible = true;
            _dialogueUI.ShowChoices(node.Choices);
        }
        else
        {
            _dialogueUI.ShowContinueIndicator();
        }
    }

    private void HandleChoiceNavigation(DialogueNode node)
    {
        if(PlayerInputHandler.NavigateUpPressed)
        {
            _dialogueUI.MoveSelection(-1);
        }
        if(PlayerInputHandler.NavigateDownPressed)
        {
            _dialogueUI.MoveSelection(1);
        }

        if(PlayerInputHandler.InteractWasPressed)
        {
            int targetIndex = node.Choices[_dialogueUI.SelectedChoiceIndex].TargetNodeIndex;
            _choicesVisible = false;
            _dialogueUI.HideChoices();
            AdvanceToNode(targetIndex);
        }
    }

    private void AdvanceToNode(int nodeIndex)
    {
        if(nodeIndex < 0 || nodeIndex >= _currentData.Nodes.Length)
        {
            EndDialogue();
            return;
        }

        _currentNodeIndex = nodeIndex;
        _typeTimer = 0f;
        _displayedCharCount = 0;
        _isTyping = true;
        _choicesVisible = false;

        _dialogueUI.ShowNode(_currentData.Nodes[_currentNodeIndex]);
    }

    private void EndDialogue()
    {
        IsDialogueActive = false;
        _currentData = null;
        _dialogueUI.Hide();
    }
}
