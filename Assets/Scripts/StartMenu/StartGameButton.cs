using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartGameButton : MonoBehaviour
{
    public string gameSceneName = "GameStart"; // EXACT name of your game scene
    public GameObject menuPanel;               // Drag your full menu panel here
    public GameObject blackScreen;             // Drag black screen panel
    public AudioSource menuMusic;              // Drag menu music AudioSource
    public float fadeDuration = 2f;            // Music fade time
    public float pauseBeforeLoad = 1f;         // Pause before scene loads

    public void PlayGame()
    {
        // Hide menu and show black screen
        if(menuPanel != null) menuPanel.SetActive(false);
        if(blackScreen != null) blackScreen.SetActive(true);

        StartCoroutine(FadeOutAndLoad());
    }

    private IEnumerator FadeOutAndLoad()
    {
        // Fade menu music
        if(menuMusic != null)
        {
            float startVolume = menuMusic.volume;
            float t = 0f;
            while(t < fadeDuration)
            {
                t += Time.deltaTime;
                menuMusic.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
                yield return null;
            }
            menuMusic.Stop();
        }

        // Pause for suspense
        yield return new WaitForSeconds(pauseBeforeLoad);

        // Load GameStart scene
        SceneManager.LoadScene(gameSceneName);
    }
}