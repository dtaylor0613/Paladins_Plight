using UnityEngine;

[DefaultExecutionOrder(100)]
public class ParallaxBackground : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Parallax Settings")]
    [Range(0f, 1f)]
    public float parallaxFactor = 0.5f;

    private Vector3 startingPosition;
    private Vector3 startingCameraPosition;

    void Start()
    {
        // Automatically find the main camera
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform == null)
        {
            Debug.LogError(
                "ParallaxBackground could not find the camera."
            );

            enabled = false;
            return;
        }

        // Store the original positions
        startingPosition = transform.position;
        startingCameraPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        // Stop movement when the game is paused
        if (cameraTransform == null || Time.timeScale == 0f)
            return;

        // Calculate how far the camera has moved
        float cameraMovement =
            cameraTransform.position.x -
            startingCameraPosition.x;

        // Calculate the parallax offset
        float parallaxOffset =
            cameraMovement * parallaxFactor;

        // Move the background horizontally
        transform.position = new Vector3(
            startingPosition.x + parallaxOffset,
            startingPosition.y,
            startingPosition.z
        );
    }
}