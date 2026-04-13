using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    [Header("Key Info")]
    public KeyInfo keyInfo;          // Drag your GameManager (KeyInfo) here

    [Header("Door Settings")]
    public Vector3 openOffset = new Vector3(0, 5, 0);  // How far door moves when opened
    public float openSpeed = 2f;                        // Speed of door opening

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen = false;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + openOffset;
    }

    void Update()
    {
        // Check if all keys have been collected
    if (!isOpen && keyInfo != null && keyInfo.KeysRemaining == 0)
        {
            OpenDoor();
        }

        if (isOpen)
        {
            transform.position = Vector3.Lerp(transform.position, openPosition, Time.deltaTime * openSpeed);
        }
    }

    void OpenDoor()
    {
        isOpen = true;
        Debug.Log("Door unlocked!");
        // Optional: play door unlock sound here
    }
}
