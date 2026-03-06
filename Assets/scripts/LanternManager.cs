using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI Sprite to Toggle")]
    public GameObject uiSprite;   // Your lantern sprite GameObject

    [Header("Animator (optional)")]
    public Animator animator;     // Optional, assign if using Animator

    [Header("Toggle Key")]
    public KeyCode toggleKey = KeyCode.F;

    [Header("Animation Speeds")]
    [Tooltip("Normal animation speed when lantern is active")]
    public float normalSpeed = 1f;

    [Tooltip("Animation speed when Shift is held")]
    public float shiftSpeed = 2f;

    private bool isActive = false;

    void Start()
    {
        if (uiSprite != null)
            uiSprite.SetActive(false); // start hidden
        else
            Debug.LogError("UIManager: No UI sprite assigned in Inspector!");
    }

    void Update()
    {
        // Toggle on/off
        if (Input.GetKeyDown(toggleKey))
        {
            isActive = !isActive;
            if (uiSprite != null)
                uiSprite.SetActive(isActive);

            // Reset animator speed when toggled on
            if (animator != null && isActive)
                animator.speed = normalSpeed;
        }

        // Check if sprite is active and shift is held
        if (animator != null && isActive)
        {
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                animator.speed = shiftSpeed; // use Inspector value
            else
                animator.speed = normalSpeed; // use Inspector value
        }
    }
}
