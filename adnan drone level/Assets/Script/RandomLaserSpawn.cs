using UnityEngine;
using UnityEngine.InputSystem;

public class RandomLaserSpawn : MonoBehaviour
{
    public Transform player;

    [Header("Spawn Timing")]
    public float spawnInterval = 43.6f;
    public float activeDuration = 8f;
    public bool hideBetweenSpawns = true;
    public bool spawnImmediatelyOnStart = true;

    [Header("Creative Mirror And Vertical Mechanic")]
    public float distanceAhead = 6f;
    public float horizontalOffset = 0f;
    public bool invertVerticalMovement = true;
    public float verticalRange = 4f;
    public float verticalSpeed = 4.5f;
    public float horizontalFollowSpeed = 5f;

    private float spawnTimer;
    private float activeTimer;
    private bool isLaserActive;
    private float startPlayerY;

    private Renderer[] renderers;
    private Collider[] colliders;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        colliders = GetComponentsInChildren<Collider>(true);
    }

    private void Start()
    {
        if (spawnImmediatelyOnStart)
        {
            TriggerCreativeLaser();
        }
        else
        {
            SetLaserVisible(false);
        }
    }

    private void Update()
    {
        if (player == null) return;

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            TriggerCreativeLaser();
            spawnTimer = 0f;
        }

        if (!isLaserActive)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;
                TriggerCreativeLaser();
            }
        }
        else
        {
            if (hideBetweenSpawns)
            {
                activeTimer += Time.deltaTime;
                if (activeTimer >= activeDuration)
                {
                    activeTimer = 0f;
                    SetLaserVisible(false);
                    return;
                }
            }

            UpdateCreativeMechanic();
        }
    }

    public void TriggerCreativeLaser()
    {
        if (player == null) return;

        startPlayerY = player.position.y;
        activeTimer = 0f;
        SetLaserVisible(true);

        Vector3 spawnPos = player.position + (player.forward * distanceAhead) + (player.right * horizontalOffset);
        transform.position = spawnPos;
    }

    private void UpdateCreativeMechanic()
    {
        float deltaYFromStart = player.position.y - startPlayerY;
        float clampedDelta = Mathf.Clamp(deltaYFromStart, -verticalRange, verticalRange);
        float targetY = invertVerticalMovement
            ? startPlayerY - clampedDelta
            : startPlayerY + clampedDelta;

        Vector3 desiredHorizontalPos = player.position + (player.forward * distanceAhead) + (player.right * horizontalOffset);
        Vector3 currentPos = transform.position;

        float nextX = Mathf.MoveTowards(currentPos.x, desiredHorizontalPos.x, horizontalFollowSpeed * Time.deltaTime);
        float nextZ = Mathf.MoveTowards(currentPos.z, desiredHorizontalPos.z, horizontalFollowSpeed * Time.deltaTime);
        float nextY = Mathf.MoveTowards(currentPos.y, targetY, verticalSpeed * Time.deltaTime);

        transform.position = new Vector3(nextX, nextY, nextZ);
    }

    private void SetLaserVisible(bool visible)
    {
        isLaserActive = visible;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].enabled = visible;
            }
        }

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null)
            {
                colliders[i].enabled = visible;
            }
        }
    }
}