using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementSFX : MonoBehaviour
{
    [Header("Movement SFX Clips (assign 2–5+)")]
    [SerializeField] private AudioClip[] movementClips;

    [Header("Step/Move Distances (units)")]
    [Tooltip("Units traveled between sounds when at or below threshold speed")]
    [SerializeField] private float walkDistance = 2f;
    [Tooltip("Units traveled between sounds when above threshold speed")]
    [SerializeField] private float sprintDistance = 1f;

    [Header("Speed Threshold")]
    [Tooltip("Horizontal speed above which we use sprint distance")]
    [SerializeField] private float sprintThreshold = 25f;

    private CharacterController cc;
    private AudioSource src;

    private Vector3 lastPosition;
    private float distAccumulator;

    void Awake()
    {
        cc = GetComponent<CharacterController>();

        // Get or add an AudioSource
        if (!TryGetComponent(out src))
        {
            src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 1f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
        }

        lastPosition = transform.position;
    }

    void Update()
    {
        // Calculate horizontal distance moved since last frame
        Vector3 delta = transform.position - lastPosition;
        delta.y = 0;
        distAccumulator += delta.magnitude;
        lastPosition = transform.position;

        // Determine movement speed
        Vector3 horizVel = new Vector3(cc.velocity.x, 0, cc.velocity.z);
        float speed = horizVel.magnitude;
        bool sprinting = speed > sprintThreshold;
        bool moving = speed > 0.1f;

        float requiredDistance = sprinting ? sprintDistance : walkDistance;

        if (moving)
        {
            // If enough distance moved and not playing, play a step sound
            if (distAccumulator >= requiredDistance)
            {
                if (sprinting && src.isPlaying)
                {
                    // Cut off current sound immediately if sprinting
                    src.Stop();
                }

                PlayMovementSFX();
                distAccumulator = 0f;
            }
        }
        else
        {
            // Reset if not moving
            if (src.isPlaying)
                src.Stop();
            distAccumulator = 0f;
        }
    }

    private void PlayMovementSFX()
    {
        if (src == null || movementClips == null || movementClips.Length == 0)
            return;

        AudioClip clip = movementClips[Random.Range(0, movementClips.Length)];
        src.clip = clip;
        src.Play();
    }
}
