using UnityEngine;

public class KeyCollectTrigger : MonoBehaviour
{
    public KeyInfo keyInfo;
    private AudioSource audioSource;

    private bool isCollected = false;   // ✅ ADD THIS

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

 private void OnTriggerEnter(Collider other)
{
    if (isCollected) return;

    if (other.CompareTag("Player"))
    {
        isCollected = true;

        if (keyInfo != null)
        {
            keyInfo.CollectKey();
        }

        // Disable collider so it cannot trigger again
        GetComponent<Collider>().enabled = false;

        // OPTIONAL IMPROVEMENT (hide key instantly)
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.enabled = false;
        }

        // Play sound then destroy
        if (audioSource != null)
        {
            audioSource.Play();
            Destroy(gameObject, audioSource.clip.length);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

}
