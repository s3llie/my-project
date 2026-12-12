using UnityEngine;

public class AutoDoor : MonoBehaviour
{
    public float openAngle = 90f; 
    public float speed = 3f;
    public string playerTag = "Player";

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen = false;
    private BoxCollider solidCollider;

    void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);

        foreach (var col in GetComponents<BoxCollider>())
        {
            if (!col.isTrigger)
            {
                solidCollider = col;
                break;
            }
        }
    }

    void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isOpen = true;
            if (solidCollider != null) solidCollider.enabled = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isOpen = false;
            if (solidCollider != null) solidCollider.enabled = true;
        }
    }
}
