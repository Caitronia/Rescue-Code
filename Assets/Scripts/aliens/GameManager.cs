using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Panels")]
    public GameObject gameOverPanel;          // already used for Game Over
    public GameObject missionSuccessPanel;    // new panel for Mission Complete

    [Header("Player & Girl")]
    public CharController_Motor playerController; // assign your player
    public GirlFollowPlayer girlFollowPlayer;     // assign your girl

    [Header("Camera")]
    public Camera mainCamera;
    public Transform successCameraPosition;   // empty object in front of player+girl

    [Header("Audio")]
    public AudioSource successAudio;          // happy music

    void Awake()
    {
        instance = this;

        // Make sure panels are inactive at start
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (missionSuccessPanel != null) missionSuccessPanel.SetActive(false);
    }

    // ======= GAME OVER =======
    public void GameOver()
    {
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    // ======= MISSION SUCCESS =======
    public void MissionSuccess()
    {
        Time.timeScale = 0f;

        // Show Mission Success panel
        if (missionSuccessPanel != null)
            missionSuccessPanel.SetActive(true);

        // Play audio
        if (successAudio != null)
            successAudio.Play();

        // Trigger dancing animations
        if (playerController != null)
            playerController.Dance();
        if (girlFollowPlayer != null)
            girlFollowPlayer.Dance();

        // Move camera to show both
        if (mainCamera != null && successCameraPosition != null)
        {
            mainCamera.transform.position = successCameraPosition.position;
            mainCamera.transform.rotation = successCameraPosition.rotation;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}