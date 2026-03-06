// StaticObjectDialogue.cs
using UnityEngine;
using UnityEngine.UI;

public class StaticObjectDialogue : MonoBehaviour
{
    [Header("General Settings")]
    public Transform player;
    public float interactionDistance = 3f;
    public GameObject dialogueUI;        // world-space UI canvas
    public Text dialogueText;            // UI Text element to display lines
    public GameObject dialogueIndicator; // optional floating icon
    public float spinSpeed = 100f;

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

    // Store original UI scale to reset each time
    private Vector3 dialogueUIInitialScale;

    void Start()
    {
        // Hide UI and indicator initially
        if (dialogueUI != null)
        {
            dialogueUI.SetActive(false);
            dialogueUIInitialScale = dialogueUI.transform.localScale;
        }
        if (dialogueIndicator != null)
            dialogueIndicator.SetActive(false);
    }

    void Update()
    {
        HandleDistanceIndicator();
        HandleInput();
        SpinIndicator();
        OrientDialogueUI();
    }

    private void HandleDistanceIndicator()
    {
        float dist = Vector3.Distance(player.position, transform.position);
        bool inRange = dist <= interactionDistance && !isTalking;

        if (dialogueIndicator != null)
            dialogueIndicator.SetActive(inRange);

        if (isTalking && dist > interactionDistance)
            EndDialogue(resetSequence: true);
    }

    private void HandleInput()
    {
        float dist = Vector3.Distance(player.position, transform.position);
        bool inRange = dist <= interactionDistance;

        if (!isTalking)
        {
            if (inRange && Input.GetKeyDown(KeyCode.E))
                StartDialogue();
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.E) && !sequenceFinished)
                AdvanceDialogue();
        }
    }

    private void StartDialogue()
    {
        isTalking = true;
        sequenceFinished = false;
        currentLine = 0;

        if (dialogueUI != null)
        {
            // Reset scale in case it shrank
            dialogueUI.transform.localScale = dialogueUIInitialScale;
            dialogueUI.SetActive(true);
        }

        dialogueText.text = dialogueSequences[currentSequenceIndex].lines[currentLine];
        if (dialogueIndicator != null)
            dialogueIndicator.SetActive(false);
    }

    private void AdvanceDialogue()
    {
        currentLine++;
        var seq = dialogueSequences[currentSequenceIndex];
        if (currentLine < seq.lines.Length)
        {
            dialogueText.text = seq.lines[currentLine];
            // ensure UI retains original scale
            if (dialogueUI != null)
                dialogueUI.transform.localScale = dialogueUIInitialScale;
        }
        else
        {
            sequenceFinished = true;
            EndDialogue(resetSequence: false);
        }
    }

    private void EndDialogue(bool resetSequence)
    {
        isTalking = false;
        if (dialogueUI != null)
            dialogueUI.SetActive(false);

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

    private void DoPostDialogueActions()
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

    private void SpinIndicator()
    {
        if (dialogueIndicator != null && dialogueIndicator.activeSelf)
            dialogueIndicator.transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);
    }

    private void OrientDialogueUI()
    {
        if (dialogueUI != null && dialogueUI.activeSelf)
        {
            Vector3 dir = player.position - dialogueUI.transform.position;
            dir.y = 0;
            if (dir.sqrMagnitude > 0.001f)
                dialogueUI.transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}
