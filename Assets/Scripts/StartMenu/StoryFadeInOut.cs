using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class StoryFadeInOut : MonoBehaviour
{
    [Header("Story Lines")]
    public TextMeshProUGUI[] lines; // Assign your story lines in order

    [Header("Fade Settings")]
    public float fadeSpeed = 1f;       // Speed of fade in/out
    public float visibleTime = 2f;     // Time each line stays fully visible

    [Header("Start Button Settings")]
    public GameObject startButton;      // The button GameObject
    public Button startButtonComponent; // The Button component
    public CanvasGroup buttonCanvasGroup; // CanvasGroup for fade animation
    public int buttonLineIndex = 5;     // 0-based index of the line where button appears (line 6)

    void Start()
    {
        if (startButton != null)
        {
            // Make button inactive and invisible at start
            startButton.SetActive(false);

            // If CanvasGroup not assigned in Inspector, get it automatically
            if (buttonCanvasGroup == null)
                buttonCanvasGroup = startButton.GetComponent<CanvasGroup>();

            if (buttonCanvasGroup != null)
            {
                buttonCanvasGroup.alpha = 0f;       // Fully invisible
                buttonCanvasGroup.interactable = false; // Disable interaction while invisible
                buttonCanvasGroup.blocksRaycasts = false; // Prevent clicks while invisible
            }

            // If Button component not assigned, get it automatically
            if (startButtonComponent == null)
                startButtonComponent = startButton.GetComponent<Button>();

            if (startButtonComponent != null)
                startButtonComponent.interactable = false; // Ensure not clickable
        }

        StartCoroutine(FadeStory());
    }

    IEnumerator FadeStory()
    {
        for (int i = 0; i < lines.Length; i++)
        {
            TextMeshProUGUI line = lines[i];
            line.alpha = 0f;

            // Fade In line
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * fadeSpeed;
                line.alpha = t;

                // Fade in button at the same time as its line
                if (i == buttonLineIndex && startButton != null && buttonCanvasGroup != null)
                {
                    startButton.SetActive(true);         // Activate button GameObject
                    buttonCanvasGroup.alpha = t;         // Fade alpha
                }

                yield return null;
            }

            // Stay visible
            yield return new WaitForSeconds(visibleTime);

            // Fade Out only if not the button line
            if (i != buttonLineIndex)
            {
                t = 1f;
                while (t > 0f)
                {
                    t -= Time.deltaTime * fadeSpeed;
                    line.alpha = t;
                    yield return null;
                }
                line.alpha = 0f;
            }
            else
            {
                // Make button fully visible and clickable after fade-in
                if (buttonCanvasGroup != null)
                {
                    buttonCanvasGroup.alpha = 1f;
                    buttonCanvasGroup.interactable = true;   // Now button can be clicked
                    buttonCanvasGroup.blocksRaycasts = true; // Enable click detection
                }

                if (startButtonComponent != null)
                    startButtonComponent.interactable = true; // Just in case
            }
        }
    }

    // Call this from the Start Button OnClick event
    public void StartGame()
    {
        Debug.Log("Game Started!");
        // Example: SceneManager.LoadScene("GameScene");
    }
}