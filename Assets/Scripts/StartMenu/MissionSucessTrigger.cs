using UnityEngine;

public class MissionSuccessTrigger : MonoBehaviour
{
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (other.CompareTag("Player"))
        {
            triggered = true;
            GameManager.instance.MissionSuccess();
        }
    }
}