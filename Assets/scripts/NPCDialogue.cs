using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    [Header("General Settings")]
    public Transform player;
    public float interactionDistance = 3f;
    public GameObject dialogueUI;
    public Text dialogueText;
    public Image dialogueBackground;
    public GameObject dialogueIndicator;

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip interactSound;
    public AudioClip dialogueSound;

    [System.Serializable]
    public class MoveAction
    {
        public GameObject objectToMove;
        public Transform destination;
    }

    [System.Serializable]
    public class DialogueSequence
    {
        public string[] lines;
        public Sprite backgroundImage;
        public bool loopUntilTriggered = false;

        [Header("Post-dialogue Actions")]
        public bool deactivateOnEnd = false;
        public GameObject[] eventsToActivate;
        public GameObject[] objectsToDeactivate;
        public MoveAction[] moveActions;
    }

    public DialogueSequence[] dialogueSequences;

    private int currentSequenceIndex = 0;
    private int currentLine = 0;
    private bool isTalking = false;
    private bool sequenceFinished = false;

    // Reference to player controller and head bob script to disable/enable movement/look and head bob
    private FPSPlayerController playerController;
    private HeadBobController headBob;

    void Start()
    {
        dialogueUI.SetActive(false);
        if (dialogueIndicator != null)
            dialogueIndicator.SetActive(false);

        // Get references
        if (player != null)
        {
            playerController = player.GetComponent<FPSPlayerController>();
            headBob = player.GetComponentInChildren<HeadBobController>();
        }
    }

    void Update()
    {
        // Always face player horizontally
        Vector3 lookAt = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(lookAt);

        HandleInput();
        CheckPlayerDistance();
    }

    void HandleInput()
    {
        float dist = Vector3.Distance(player.position, transform.position);

        if (dist <= interactionDistance && Input.GetKeyDown(KeyCode.E))
        {
            if (!isTalking)
            {
                StartDialogue();
                PlaySound(interactSound);
            }
            else if (!sequenceFinished)
            {
                AdvanceDialogue();
                PlaySound(dialogueSound);
            }
        }
    }

    void CheckPlayerDistance()
    {
        float dist = Vector3.Distance(player.position, transform.position);

        if (dialogueIndicator != null)
            dialogueIndicator.SetActive(dist <= interactionDistance && !isTalking);

        if (isTalking && dist > interactionDistance)
            EndDialogue(resetSequence: true);
    }

    void StartDialogue()
    {
        isTalking = true;
        sequenceFinished = false;
        currentLine = 0;
        dialogueUI.SetActive(true);

        // Disable player movement/look and head bob during dialogue
        if (playerController != null)
            playerController.isDialogueActive = true;
        if (headBob != null)
            headBob.enabled = false;

        var seq = dialogueSequences[currentSequenceIndex];
        dialogueText.text = seq.lines[currentLine];

        if (dialogueBackground != null)
        {
            if (seq.backgroundImage != null)
            {
                dialogueBackground.sprite = seq.backgroundImage;
                dialogueBackground.enabled = true;
            }
            else
            {
                dialogueBackground.enabled = false;
            }
        }

        if (dialogueIndicator != null)
            dialogueIndicator.SetActive(false);
    }

    void AdvanceDialogue()
    {
        currentLine++;
        var seq = dialogueSequences[currentSequenceIndex];
        if (currentLine < seq.lines.Length)
        {
            dialogueText.text = seq.lines[currentLine];
        }
        else
        {
            sequenceFinished = true;
            EndDialogue(resetSequence: false);
        }
    }

    void EndDialogue(bool resetSequence)
    {
        isTalking = false;
        dialogueUI.SetActive(false);

        // Re-enable player movement/look and head bob
        if (playerController != null)
            playerController.isDialogueActive = false;
        if (headBob != null)
            headBob.enabled = true;

        if (resetSequence)
        {
            currentLine = 0;
        }
        else if (sequenceFinished)
        {
            DoPostDialogueActions();

            var seq = dialogueSequences[currentSequenceIndex];
            if (!seq.loopUntilTriggered && currentSequenceIndex < dialogueSequences.Length - 1)
                currentSequenceIndex++;
        }
    }

    void DoPostDialogueActions()
    {
        var seq = dialogueSequences[currentSequenceIndex];

        if (seq.deactivateOnEnd)
            gameObject.SetActive(false);

        if (seq.eventsToActivate != null)
        {
            foreach (var go in seq.eventsToActivate)
                if (go != null)
                    go.SetActive(true);
        }

        if (seq.objectsToDeactivate != null)
        {
            foreach (var go in seq.objectsToDeactivate)
                if (go != null)
                    go.SetActive(false);
        }

        if (seq.moveActions != null)
        {
            foreach (var ma in seq.moveActions)
            {
                if (ma.objectToMove != null && ma.destination != null)
                    ma.objectToMove.transform.position = ma.destination.position;
            }
        }
    }

    public void TriggerNextSequence()
    {
        if (currentSequenceIndex < dialogueSequences.Length - 1)
        {
            currentSequenceIndex++;
            sequenceFinished = false;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
