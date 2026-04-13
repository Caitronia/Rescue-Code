using UnityEngine;
using TMPro;

public class WallDialogueTrigger : MonoBehaviour
{
    public GameObject codePanel;
    public TMP_InputField inputField; // assign input field from panel

    void Start()
    {
        if (codePanel != null)
            codePanel.SetActive(false); // hide initially
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (codePanel != null)
                codePanel.SetActive(true); // always show when triggered
        }
    }

    // Called by the X button
    public void CloseCodePanel()
    {
        if (codePanel != null)
            codePanel.SetActive(false);

        if (inputField != null)
            inputField.text = ""; // clear previous input
    }
}