using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HexasphereGrid;

public class spawnManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Tooltip("World position where the robot will be spawned.")]
    public Vector3 spawnPoint;
    [Tooltip("Parent transform for the spawned robots.")]
    public Transform spawnParent;
    [Tooltip("Destination transform for the robot's movement.")]
    public Transform destination;
    [Tooltip("Starting transform/position reference.")]
    public Transform start;
    [Tooltip("The robot prefab to instantiate.")]
    public GameObject robotPrefab;
    [Tooltip("Height of the robot relative to the tile.")]
    public int robotHeight;

    [Header("Dependencies")]
    [Tooltip("Reference to the Hexasphere instance.")]
    public Hexasphere hexasphere;

    // Event to add the new unit to a turret list or similar manager
    public delegate void AddToTurretList(Transform target);
    public static event AddToTurretList addToList;

    void Start()
    {
        if (hexasphere == null)
        {
            hexasphere = Hexasphere.GetInstance("Hexasphere");
        }
    }

    void OnEnable()
    {
        fixedButton.sendInitiate += OnSendInitiate;
    }

    void OnDisable()
    {
        fixedButton.sendInitiate -= OnSendInitiate;
    }

    private void OnSendInitiate()
    {
        StartCoroutine(SpawnAndMoveRoutine());
    }

    private IEnumerator SpawnAndMoveRoutine()
    {
        // Spawn the robot
        if (robotPrefab == null)
        {
            Debug.LogError("Robot Prefab is not assigned in spawnManager.");
            yield break;
        }

        GameObject newRobot = Instantiate(robotPrefab, spawnPoint, Quaternion.identity);
        if (spawnParent != null)
        {
            newRobot.transform.SetParent(spawnParent, true);
        }

        // Notify listeners
        addToList?.Invoke(newRobot.transform);

        // Align to Hexasphere tile
        if (hexasphere != null && start != null)
        {
            int spawnTile = hexasphere.GetTileAtLocalPos(start.position);
            hexasphere.ParentAndAlignToTile(newRobot, spawnTile, robotHeight, false, false, 1f);

            Unit thisUnit = newRobot.GetComponent<Unit>();
            if (thisUnit != null)
            {
                thisUnit.currentTile = spawnTile;
            }
        }

        // Wait a frame to ensure initialization is complete
        yield return null;

        // Initiate movement
        sendUnit thisSendUnit = newRobot.GetComponent<sendUnit>();
        if (thisSendUnit != null)
        {
            thisSendUnit.destinationTransform = destination;
            thisSendUnit.startingTransform = start;
            thisSendUnit.initiate();
        }
        else
        {
            Debug.LogWarning("Spawned robot does not have a 'sendUnit' component.");
        }
    }
}
