using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Loading : MonoBehaviour
{
    [System.Serializable]
    public class DialogueBubble
    {
        public enum Speaker { Left, Right }
        public Speaker speaker;
        public Sprite bubbleImage;
        public string sentence;
    }

    [Header("UI Elements")]
    public Image leftBubble;
    public Image rightBubble;
    public Text sentenceText;
    public Button nextButton;
    public Button prevButton;

    [Header("Dialogue Sequence")]
    public List<DialogueBubble> dialogueSequence;

    private int currentIndex = 0;

    void Start()
    {
        nextButton.onClick.AddListener(NextDialogue);
        prevButton.onClick.AddListener(PreviousDialogue);
        UpdateDialogue();
    }

    void NextDialogue()
    {
        if (currentIndex < dialogueSequence.Count - 1)
        {
            currentIndex++;
            UpdateDialogue();
        }
    }

    void PreviousDialogue()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            UpdateDialogue();
        }
    }

    void UpdateDialogue()
    {
        if (dialogueSequence.Count == 0) return;

        var current = dialogueSequence[currentIndex];

        if (current.speaker == DialogueBubble.Speaker.Left)
        {
            leftBubble.gameObject.SetActive(true);
            rightBubble.gameObject.SetActive(false);
            leftBubble.sprite = current.bubbleImage;
        }
        else
        {
            leftBubble.gameObject.SetActive(false);
            rightBubble.gameObject.SetActive(true);
            rightBubble.sprite = current.bubbleImage;
        }

        sentenceText.text = current.sentence;

        prevButton.interactable = currentIndex > 0;
        nextButton.interactable = currentIndex < dialogueSequence.Count - 1;
    }
}