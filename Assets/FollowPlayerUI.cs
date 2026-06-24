using UnityEngine;

public class FollowPlayerUI : MonoBehaviour
{
    public Transform player; // Reference to the player
    public Vector3 offset; // Offset from the player's position
    private RectTransform uiBar; // Reference to the UI bar RectTransform

    void Start()
    {
        uiBar = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (player != null)
        {
            // Convert the player's world position to screen position
            Vector3 screenPosition = RectTransformUtility.WorldToScreenPoint(Camera.main, player.position + offset);

            // Update the UI bar's position
            uiBar.position = screenPosition;

            // Ensure the UI bar faces the screen
            uiBar.rotation = Quaternion.identity;
        }
    }
}
