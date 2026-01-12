using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HexasphereGrid;

public class sendUnit : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("The destination Transform target.")]
    public Transform destinationTransform;
    [Tooltip("The starting Transform reference.")]
    public Transform startingTransform;
    [Tooltip("How quickly this unit moves between tiles.")]
    public float moveSpeed = 5f;

    [Header("State")]
    [Tooltip("Bool that shows if the unit is currently moving")]
    public bool moving;
    [Tooltip("The current destination tile index.")]
    public int destination;
    [Tooltip("The reference to the tile on which this unit currently resides")]
    public int currentTile;

    [Header("Dependencies")]
    public Unit thisUnit;
    [Tooltip("The instance of the Hexasphere which this unit resides on")]
    public Hexasphere hexa;

    private Coroutine moveCoroutine;
    
    void Start()
    {
        if (hexa == null)
        {
            hexa = Hexasphere.GetInstance("Hexasphere");
        }

        if (thisUnit == null)
        {
            thisUnit = gameObject.GetComponent<Unit>();
        }
    }

    public void initiate()
    {
        if (hexa == null)
        {
            Debug.LogError("Hexasphere instance not found.");
            return;
        }

        if (destinationTransform == null || startingTransform == null)
        {
            Debug.LogError("Destination or Starting Transform not assigned.");
            return;
        }

        int startTile = hexa.GetTileAtLocalPos(startingTransform.position);
        int targetTile = hexa.GetTileAtLocalPos(destinationTransform.position);

        // Toggle destination: if already at target, go back to start (logic from original code preserved)
        // Wait, the original logic was comparing `destination` (field) with targetTile.
        // But `destination` was not initialized. Assuming it defaults to 0.
        // The original logic:
        // if(destination == targetTile) destination = startTile; else destination = targetTile;

        // Let's stick to setting it to the targetTile usually, or toggling if this script is persistent.
        // Since this script seems to be on the spawned robot, maybe it just goes to destination.
        // However, keeping original toggle logic just in case:
        if (destination == targetTile)
        {
            destination = startTile;
        }
        else
        {
            destination = targetTile;
        }

        if (thisUnit != null && thisUnit.stateMachine != null)
        {
            thisUnit.stateMachine.ChangeState(new sendToDestination(thisUnit));
        }
        else
        {
            Debug.LogWarning("Unit or StateMachine is null. Cannot change state.");
        }
    }

    public void startSend(int destinationInt)
    {
        if (thisUnit != null)
        {
            currentTile = thisUnit.currentTile;
        }
        
        List<int> path = findPath(destinationInt);
        if (path != null && path.Count > 0)
        {
            if (moveCoroutine != null) StopCoroutine(moveCoroutine);
            moveCoroutine = StartCoroutine(MoveRoutine(path));
        }
        else
        {
            Debug.LogWarning("No path found to destination: " + destinationInt);
        }
    }

    public void stopMove()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }
    }

    public List<int> findPath(int tileThere)
    {
        if (hexa == null) return null;

        int tileHere = hexa.GetTileAtLocalPos(transform.position);
        return hexa.FindPath(tileHere, tileThere, 0, -1);
    }

    private IEnumerator MoveRoutine(List<int> path)
    {
        if (path == null || path.Count == 0) yield break;

        currentTile = path[0];

        // Ensure smooth rotation initialization
        Vector3 lastPos = transform.position;

        for (int i = 0; i < path.Count; i++)
        {
            int nextTileIndex = path[i];
            Vector3 startPos = transform.position;
            Vector3 destinationPos = hexa.GetTileCenter(nextTileIndex);
            
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * moveSpeed;

                // Slerp for smoother movement on a sphere (if Hexasphere is spherical)
                transform.position = Vector3.Slerp(startPos, destinationPos, t);

                Vector3 lookDir = transform.position - lastPos;
                if (lookDir != Vector3.zero)
                {
                    // Align forward with movement, up with surface normal (away from sphere center)
                    Vector3 upDir = transform.position - hexa.transform.position;
                    if (upDir != Vector3.zero)
                    {
                        transform.rotation = Quaternion.LookRotation(lookDir, upDir);
                    }
                }
                
                lastPos = transform.position;
                yield return null;
            }

            currentTile = nextTileIndex;
            if (thisUnit != null)
            {
                thisUnit.currentTile = currentTile;
            }
        }

        if (thisUnit != null && thisUnit.stateMachine != null)
        {
            thisUnit.stateMachine.ChangeState(new Idle(thisUnit));
        }
    }
}
