using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Camera Movement")]
    public float smoothTime = 0.15f;
    public float horizontalOffset = 0f;

    [Header("Arena Limits")]
    public float leftBoundary = -10.24f;
    public float rightBoundary = 10.24f;

    private Camera mainCamera;
    private float fixedY;
    private float fixedZ;
    private float currentVelocity;

    void Awake()
    {
        mainCamera = GetComponent<Camera>();

        // Preserve the camera's vertical position
        // and distance from the scene
        fixedY = transform.position.y;
        fixedZ = transform.position.z;

        // Automatically find the player if necessary
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    void LateUpdate()
    {
        if (player == null || Time.timeScale == 0f)
            return;

        // Calculate the horizontal viewing distance
        float halfWidth =
            mainCamera.orthographicSize * mainCamera.aspect;

        // Calculate the allowed camera positions
        float minimumX = leftBoundary + halfWidth;
        float maximumX = rightBoundary - halfWidth;

        float targetX;

        // Center the camera if the entire arena fits
        // within the camera's viewing area
        if (minimumX >= maximumX)
        {
            targetX = (leftBoundary + rightBoundary) / 2f;
        }
        else
        {
            targetX = Mathf.Clamp(
                player.position.x + horizontalOffset,
                minimumX,
                maximumX
            );
        }

        // Smoothly follow the player's horizontal movement
        float smoothedX = Mathf.SmoothDamp(
            transform.position.x,
            targetX,
            ref currentVelocity,
            smoothTime
        );

        // Prevent the camera from moving outside the arena
        if (minimumX < maximumX)
        {
            smoothedX = Mathf.Clamp(
                smoothedX,
                minimumX,
                maximumX
            );
        }
        else
        {
            smoothedX = targetX;
        }

        // Move horizontally while preserving Y and Z
        transform.position = new Vector3(
            smoothedX,
            fixedY,
            fixedZ
        );
    }
}