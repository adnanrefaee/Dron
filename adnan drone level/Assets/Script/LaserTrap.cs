using UnityEngine;

public class LaserTrap : MonoBehaviour
{
    [Header("Player & Beam")]
    public Transform playerTarget;
    public GameObject laserBeamObject;

    [Header("Timing")]
    public bool activateOnlyWhenPlayerNear = false;
    public float activationDistance = 15f;

    [Header("Detection")]
    public string cargoTag = "Cargo";

    private bool isLaserActive = true;

    private void Start()
    {
        SetLaserState(!activateOnlyWhenPlayerNear);
    }

    private void FixedUpdate()
    {
        if (!activateOnlyWhenPlayerNear || playerTarget == null) return;

        float dist = Vector3.Distance(transform.position, playerTarget.position);
        bool shouldBeActive = dist <= activationDistance;

        if (shouldBeActive != isLaserActive)
        {
            SetLaserState(shouldBeActive);
        }
    }

    private void SetLaserState(bool active)
    {
        isLaserActive = active;
        if (laserBeamObject != null)
        {
            laserBeamObject.SetActive(active);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isLaserActive) return;

        if (other.CompareTag(cargoTag))
        {
            other.gameObject.SetActive(false);
            Debug.Log("Cargo hit laser!");
        }
    }
}