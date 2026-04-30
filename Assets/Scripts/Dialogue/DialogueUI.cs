using UnityEngine;
using TMPro;

/// <summary>
/// Manages the dialogue canvas elements: speaker name, body text, choices, and continue indicator.
/// Attach to the DialogueCanvas prefab root.
/// </summary>
public class DialogueUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject _dialoguePanel;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI _speakerNameText;
    [SerializeField] private TextMeshProUGUI _dialogueText;

    [Header("Choices")]
    [SerializeField] private GameObject _choiceContainer;
    [SerializeField] private TextMeshProUGUI[] _choiceTexts;
    [SerializeField] private Color _normalChoiceColor = Color.white;
    [SerializeField] private Color _selectedChoiceColor = Color.yellow;

    [Header("Indicators")]
    [SerializeField] private GameObject _continueIndicator;

    public int SelectedChoiceIndex { get; private set; }
    private int _choiceCount;

    /// <summary>
    /// Show the dialogue panel and populate it with a node's data.
    /// </summary>
    public void ShowNode(DialogueNode node)
    {
        _dialoguePanel.SetActive(true);

        _speakerNameText.text = node.SpeakerName;
        _dialogueText.text = node.Text;
        _dialogueText.maxVisibleCharacters = 0;

        _continueIndicator.SetActive(false);

        HideChoices();
    }

    /// <summary>
    /// Set how many characters of the dialogue text are visible (typewriter effect).
    /// </summary>
    public void SetVisibleCharacters(int count)
    {
        _dialogueText.maxVisibleCharacters = count;
    }

    /// <summary>
    /// Show the continue indicator (text is fully displayed, no choices).
    /// </summary>
    public void ShowContinueIndicator()
    {
        _continueIndicator.SetActive(true);
    }

    /// <summary>
    /// Display branching choices for the player to select from.
    /// </summary>
    public void ShowChoices(DialogueChoice[] choices)
    {
        _choiceContainer.SetActive(true);
        _choiceCount = choices.Length;
        SelectedChoiceIndex = 0;

        for(int i = 0; i < _choiceTexts.Length; i++)
        {
            if(i < choices.Length)
            {
                _choiceTexts[i].gameObject.SetActive(true);
                _choiceTexts[i].text = choices[i].ChoiceText;
            }
            else
            {
                _choiceTexts[i].gameObject.SetActive(false);
            }
        }

        UpdateChoiceHighlight();
    }

    /// <summary>
    /// Move the choice selection up (-1) or down (+1), wrapping around.
    /// </summary>
    public void MoveSelection(int direction)
    {
        SelectedChoiceIndex += direction;

        if(SelectedChoiceIndex < 0)
            SelectedChoiceIndex = _choiceCount - 1;
        else if(SelectedChoiceIndex >= _choiceCount)
            SelectedChoiceIndex = 0;

        UpdateChoiceHighlight();
    }

    public void HideChoices()
    {
        _choiceContainer.SetActive(false);
        SelectedChoiceIndex = 0;
    }

    public void Hide()
    {
        _dialoguePanel.SetActive(false);
    }

    private void UpdateChoiceHighlight()
    {
        for(int i = 0; i < _choiceCount; i++)
        {
            _choiceTexts[i].color = (i == SelectedChoiceIndex) ? _selectedChoiceColor : _normalChoiceColor;
        }
    }
}
