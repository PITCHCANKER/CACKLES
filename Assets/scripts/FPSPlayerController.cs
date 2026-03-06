using UnityEngine;
using UnityEngine.UI;

public class FPSPlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float gravity = 9.8f;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Stamina Settings")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 15f;
    [SerializeField] private float staminaRegenRate = 10f;
    [SerializeField] private float exhaustionThreshold = 5f;
    [SerializeField] private float recoveryThreshold = 50f;

    private float currentStamina;
    private bool isSprinting = false;
    private bool isExhausted = false;

    [Header("UI")]
    public Slider staminaSlider;

    [Header("Look Settings")]
    [SerializeField] private float lookSensitivity = 2f;
    [SerializeField] private float lookXLimit = 80f;

    [Header("Hiding Settings")]
    [SerializeField] private float hideInteractionDistance = 2f;
    [SerializeField] private LayerMask hideableObjectsLayer;

    [Header("Flashlight Settings")]
    [SerializeField] private GameObject flashlight;

    private CharacterController characterController;
    private Camera playerCamera;
    private float rotationX = 0;
    private Vector3 moveDirection = Vector3.zero;
    private float currentSpeed;
    private bool isHidden = false;
    private GameObject currentHideableObject;
    private Vector3 originalPosition;

    [HideInInspector]
    public bool isDialogueActive = false;  // Added: Flag to pause movement/look during dialogue

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>();

        currentSpeed = walkSpeed;
        currentStamina = maxStamina;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
        }

        if (flashlight != null)
        {
            flashlight.SetActive(false);  // Start with flashlight off
        }
    }

    void Update()
    {
        if (!isHidden && !isDialogueActive)  // Modified: Pause movement & look during dialogue
        {
            HandleLook();
            HandleMovement();
            CheckForHidingSpots();
        }
        else if (isHidden)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Unhide();
            }
        }

        RegenerateStamina();
        UpdateStaminaUI();
        HandleFlashlightToggle();
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

        transform.rotation *= Quaternion.Euler(0, mouseX, 0);
    }

    void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 forward = transform.forward * moveZ;
        Vector3 right = transform.right * moveX;
        Vector3 move = (forward + right).normalized;

        bool isMoving = move.magnitude > 0.1f;
        bool shiftHeld = Input.GetKey(KeyCode.LeftShift);
        bool wantsToSprint = shiftHeld && isMoving;

        if (isExhausted)
        {
            if (currentStamina >= recoveryThreshold)
            {
                isExhausted = false;
            }
        }

        if (!isExhausted && wantsToSprint && currentStamina > exhaustionThreshold)
        {
            isSprinting = true;
            currentSpeed = sprintSpeed;

            currentStamina -= staminaDrainRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);

            if (currentStamina <= exhaustionThreshold)
            {
                isExhausted = true;
                isSprinting = false;
            }
        }
        else
        {
            isSprinting = false;
            currentSpeed = walkSpeed;
        }

        Vector3 movement = move * currentSpeed;

        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }
        else
        {
            moveDirection.y = -0.5f;

            if (Input.GetButtonDown("Jump"))
            {
                moveDirection.y = Mathf.Sqrt(jumpHeight * 2f * gravity);
            }
        }

        moveDirection.x = movement.x;
        moveDirection.z = movement.z;

        characterController.Move(moveDirection * Time.deltaTime);
    }

    void RegenerateStamina()
    {
        if (!isSprinting && currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
        }
    }

    void UpdateStaminaUI()
    {
        if (staminaSlider != null)
        {
            staminaSlider.value = currentStamina;
        }
    }

    void CheckForHidingSpots()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RaycastHit hit;
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, hideInteractionDistance, hideableObjectsLayer))
            {
                currentHideableObject = hit.collider.gameObject;
                Hide(currentHideableObject);
            }
        }
    }

    void Hide(GameObject hideableObject)
    {
        isHidden = true;
        originalPosition = transform.position;

        characterController.enabled = false;

        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = false;
        }

        playerCamera.enabled = false;

        Debug.Log("Player hidden in " + hideableObject.name);
    }

    void Unhide()
    {
        isHidden = false;

        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = true;
        }

        playerCamera.enabled = true;
        transform.position = originalPosition;
        characterController.enabled = true;

        Debug.Log("Player unhidden");
    }

    void HandleFlashlightToggle()
    {
        if (Input.GetKeyDown(KeyCode.F) && flashlight != null)
        {
            flashlight.SetActive(!flashlight.activeSelf);
        }
    }
}