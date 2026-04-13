using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public TMP_Text feedbackText;

    public void ShowMessage(string message, Color color)
    {
        StartCoroutine(ShowMessageRoutine(message, color));
    }

    IEnumerator ShowMessageRoutine(string message, Color color)
    {
        feedbackText.gameObject.SetActive(true);
        feedbackText.text = message;
        feedbackText.color = color;

        yield return new WaitForSeconds(10f);

        feedbackText.gameObject.SetActive(false);
    }
}