using UnityEngine;
using TMPro;
using System.Collections;

public class HintTrigger : MonoBehaviour
{
    [Header("Hint UI")]
    public TextMeshProUGUI hintText;

    public float fadeSpeed = 2f;
    public float visibleTime = 15f; // ✅ 15 seconds

    private Coroutine currentHintRoutine;

    private string hintMessage =
        "In the silence of the chamber, the circle trembles first, " +
        "the seventh sentinel stands firm, the storm twins whisper the third, " +
        "and the void sighs the last. Only the vigilant may speak this code.";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // If already showing hint, restart it
            if (currentHintRoutine != null)
                StopCoroutine(currentHintRoutine);

            currentHintRoutine = StartCoroutine(ShowHint());
        }
    }

    IEnumerator ShowHint()
    {
        hintText.text = hintMessage;
        hintText.alpha = 0f;

        // Fade In
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            hintText.alpha = t;
            yield return null;
        }

        yield return new WaitForSeconds(visibleTime);

        // Fade Out
        t = 1f;
        while (t > 0f)
        {
            t -= Time.deltaTime * fadeSpeed;
            hintText.alpha = t;
            yield return null;
        }

        hintText.alpha = 0f;
    }
}