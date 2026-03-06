using UnityEngine;

public class HeadBobController : MonoBehaviour
{
    public CharacterController controller;
    public float baseBobFrequency = 8f;    // Base bob frequency when walking
    public float sprintMultiplier = 2f;    // Frequency multiplier when sprinting
    public float bobAmplitude = 0.05f;     // Amount of vertical bob
    public float smoothSpeed = 10f;        // Smoothness of the bobbing

    private Vector3 startPos;              // Initial camera position
    private float bobTimer;                // Time accumulator for sine wave

    void Start()
    {
        startPos = transform.localPosition;

        if (controller == null)
        {
            controller = GetComponentInParent<CharacterController>();
        }

        if (controller == null)
        {
            Debug.LogWarning("HeadBobController: CharacterController not found.");
        }
    }

    void Update()
    {
        if (controller == null)
        {
            Debug.LogWarning("HeadBobController: No CharacterController assigned.");
            return;
        }

        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        float speed = horizontalVelocity.magnitude;

        bool isSprinting = Input.GetKey(KeyCode.LeftShift); // Check if sprint key is held
        float currentBobFrequency = isSprinting ? baseBobFrequency * sprintMultiplier : baseBobFrequency;

        if (speed > 0.1f && controller.isGrounded)
        {
            bobTimer += Time.deltaTime * currentBobFrequency;
            float bobOffset = Mathf.Sin(bobTimer) * bobAmplitude;
            Vector3 targetPosition = new Vector3(startPos.x, startPos.y + bobOffset, startPos.z);

            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * smoothSpeed);
        }
        else
        {
            bobTimer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, startPos, Time.deltaTime * smoothSpeed);
        }
    }
}
