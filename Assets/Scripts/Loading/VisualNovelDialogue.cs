using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class Dialogue
{
    public string characterName;
    [TextArea(3, 10)]
    public string dialogueText;
    public Sprite characterSprite;
    public bool isLeftCharacter = true;
    public AudioClip voiceClip;
}

public enum CharacterPosition
{
    Left,
    Right
}

public class VisualNovelDialogue : MonoBehaviour
{
    [Header("UI Components")]
    public GameObject dialoguePanel;
    public Image leftCharacterImage;
    public Image rightCharacterImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public GameObject continueIndicator;

    [Header("Dialogue Settings")]
    public float typingSpeed = 0.05f;
    public float autoProgressDelay = 3.0f;
    public bool autoProgress = false;

    [Header("Audio Settings")]
    public AudioClip typingSound;
    public AudioClip nextDialogueSound;
    public AudioSource audioSource;

    [Header("Test Dialogues")]
    public List<Dialogue> testDialogues;

    private Queue<Dialogue> dialogueQueue;
    private bool isTyping = false;
    private string currentSentence;
    private Coroutine typingCoroutine;
    private Coroutine autoProgressCoroutine;
    private List<Dialogue> dialogueHistory = new List<Dialogue>();

    void Start()
    {
        dialogueQueue = new Queue<Dialogue>();
        dialoguePanel.SetActive(false);
        continueIndicator.SetActive(false);

        // 초기 이미지 설정
        SetCharacterAlpha(leftCharacterImage, 0.3f);
        SetCharacterAlpha(rightCharacterImage, 0.3f);

        // 오디오 소스가 없으면 생성
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        // 마우스 좌클릭 또는 스페이스바로 다음 대화
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && dialoguePanel.activeSelf)
        {
            DisplayNextDialogue();
        }
    }

    // 대화 시작
    public void StartDialogue(List<Dialogue> dialogues)
    {
        dialogueQueue.Clear();
        dialogueHistory.Clear();
        dialoguePanel.SetActive(true);

        foreach (Dialogue dialogue in dialogues)
        {
            dialogueQueue.Enqueue(dialogue);
        }

        DisplayNextDialogue();
    }

    // 다음 대화 표시
    public void DisplayNextDialogue()
    {
        if (isTyping)
        {
            CompleteSentence();
            return;
        }

        if (dialogueQueue.Count == 0)
        {
            EndDialogue();
            return;
        }

        // 오디오 효과음 재생
        if (nextDialogueSound != null)
            audioSource.PlayOneShot(nextDialogueSound);

        Dialogue currentDialogue = dialogueQueue.Dequeue();
        dialogueHistory.Add(currentDialogue);

        SetupCharacterImages(currentDialogue);
        nameText.text = currentDialogue.characterName;
        currentSentence = currentDialogue.dialogueText;

        // 타이핑 효과 시작
        typingCoroutine = StartCoroutine(TypeSentence(currentSentence));

        // 보이스 클립 재생
        if (currentDialogue.voiceClip != null)
            audioSource.PlayOneShot(currentDialogue.voiceClip);

        // 자동 진행 설정
        if (autoProgressCoroutine != null)
            StopCoroutine(autoProgressCoroutine);

        if (autoProgress)
            autoProgressCoroutine = StartCoroutine(AutoProgress());
    }

    // 캐릭터 이미지 설정
    private void SetupCharacterImages(Dialogue dialogue)
    {
        if (dialogue.isLeftCharacter)
        {
            leftCharacterImage.sprite = dialogue.characterSprite;
            SetCharacterAlpha(leftCharacterImage, 1f);
            SetCharacterAlpha(rightCharacterImage, 0.3f);
        }
        else
        {
            rightCharacterImage.sprite = dialogue.characterSprite;
            SetCharacterAlpha(rightCharacterImage, 1f);
            SetCharacterAlpha(leftCharacterImage, 0.3f);
        }
    }

    // 타이핑 효과 코루틴
    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        continueIndicator.SetActive(false);
        dialogueText.text = "";

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;

            // 타이핑 효과음
            if (typingSound != null && letter != ' ')
                audioSource.PlayOneShot(typingSound, 0.2f);

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        continueIndicator.SetActive(true);
    }

    // 자동 진행 코루틴
    IEnumerator AutoProgress()
    {
        yield return new WaitForSeconds(autoProgressDelay);
        DisplayNextDialogue();
    }

    // 문장 즉시 완성
    private void CompleteSentence()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialogueText.text = currentSentence;
        isTyping = false;
        continueIndicator.SetActive(true);
    }

    // 캐릭터 이미지 알파값 설정
    private void SetCharacterAlpha(Image image, float alpha)
    {
        if (image != null)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }

    // 대화 종료
    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        Debug.Log("대화 종료");
    }

    // 테스트 대화 시작
    public void StartTestDialogue()
    {
        if (testDialogues.Count > 0)
            StartDialogue(testDialogues);
    }

    // 대화 기록 보기
    public List<Dialogue> GetDialogueHistory()
    {
        return dialogueHistory;
    }

    // 타이핑 속도 변경
    public void SetTypingSpeed(float speed)
    {
        typingSpeed = speed;
    }

    // 자동 진행 토글
    public void ToggleAutoProgress(bool enabled)
    {
        autoProgress = enabled;
    }
}