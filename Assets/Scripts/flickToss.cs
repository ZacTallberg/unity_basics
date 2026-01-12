using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flickToss : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Tooltip("The position where the object will be spawned.")]
    public Vector3 spawnPosition;
    [Tooltip("The prefab to spawn and flick.")]
    public GameObject seedPrefab;

    [Header("Flick Settings")]
    [Tooltip("Multiplier for the flick force.")]
    public float speedMultiplier = 0.1f;
    [Tooltip("Maximum force magnitude.")]
    public float speedLimiter = 50f;
    [Tooltip("Depth into the screen for the swipe projection.")]
    public float zDepth = 10f;
    [Tooltip("Additional forward force to ensure the object goes 'into' the screen.")]
    public float forwardForceMultiplier = 1.0f;

    void OnEnable()
    {
        // Subscribe to the swipe end event
        IT_Gesture.onSwipeEndE += OnSwipe;
    }

    void OnDisable()
    {
        // Unsubscribe to prevent memory leaks or errors
        IT_Gesture.onSwipeEndE -= OnSwipe;
    }

    public void OnSwipe(SwipeInfo swipe)
    {
        if (seedPrefab == null)
        {
            Debug.LogError("Seed Prefab is not assigned in flickToss.");
            return;
        }

        if (Camera.main == null)
        {
            Debug.LogError("Main Camera is missing.");
            return;
        }

        // Convert screen swipe points to world points at a specific depth
        Vector3 worldStart = Camera.main.ScreenToWorldPoint(new Vector3(swipe.startPoint.x, swipe.startPoint.y, zDepth));
        Vector3 worldEnd = Camera.main.ScreenToWorldPoint(new Vector3(swipe.endPoint.x, swipe.endPoint.y, zDepth));

        // Calculate the direction vector in world space
        Vector3 throwDirection = (worldEnd - worldStart).normalized;
        
        // Calculate force magnitude based on swipe speed
        // swipe.speed is likely in pixels/second.
        float forceMagnitude = swipe.speed * speedMultiplier;
        forceMagnitude = Mathf.Clamp(forceMagnitude, 0, speedLimiter);

        // Calculate the final force vector
        // We combine the swipe direction with a forward component relative to the camera
        // to ensure the object is thrown "into" the scene.
        Vector3 forceVector = throwDirection * forceMagnitude;

        // Add forward component relative to camera orientation
        forceVector += Camera.main.transform.forward * forceMagnitude * forwardForceMultiplier;

        // Instantiate the object at the defined spawn position
        GameObject seed = Instantiate(seedPrefab, spawnPosition, Quaternion.identity);
        
        // Apply the force
        Rigidbody rb = seed.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(forceVector, ForceMode.Impulse);
        }
        else
        {
            Debug.LogWarning("Spawned object does not have a Rigidbody component.");
        }
    }
}
