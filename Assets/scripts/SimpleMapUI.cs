using UnityEngine;
using UnityEngine.UI;

public class SimpleMapUI : MonoBehaviour
{
    [Header("References")]
    public RectTransform mapPanel;
    public RectTransform mapCursor;
    public Transform player;
    public RectTransform mapImage;

    [Header("World to Map Mapping")]
    public Vector2 worldBottomLeft;
    public Vector2 worldTopRight;
    public Vector2 mapOriginOffset = Vector2.zero;  // Offset in UI pixels

    [Header("Audio")]
    public AudioClip openSound;
    public AudioClip closeSound;
    public AudioSource audioSource;

    private bool mapVisible = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            mapVisible = !mapVisible;
            mapPanel.gameObject.SetActive(mapVisible);

            // Play sound
            if (audioSource != null)
            {
                AudioClip clipToPlay = mapVisible ? openSound : closeSound;
                if (clipToPlay != null)
                    audioSource.PlayOneShot(clipToPlay);
            }
        }

        if (mapVisible)
        {
            UpdateCursorPosition();
        }
    }

    void UpdateCursorPosition()
    {
        Vector3 playerPos = player.position;

        float normX = Mathf.InverseLerp(worldBottomLeft.x, worldTopRight.x, playerPos.x);
        float normY = Mathf.InverseLerp(worldBottomLeft.y, worldTopRight.y, playerPos.z);

        float mapWidth = mapImage.rect.width;
        float mapHeight = mapImage.rect.height;

        // Apply offset
        mapCursor.anchoredPosition = new Vector2(
            normX * mapWidth,
            normY * mapHeight
        ) + mapOriginOffset;

        // Rotate cursor to match player facing direction
        float yRotation = player.eulerAngles.y;
        mapCursor.localRotation = Quaternion.Euler(0, 0, -yRotation);
    }
}
