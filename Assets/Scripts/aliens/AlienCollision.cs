using UnityEngine;

public class AlienCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player touched alien!"); // TEST
            GameManager.instance.GameOver();
        }
    }
}