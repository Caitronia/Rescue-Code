using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharController_Motor : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 6.0f;
    public float sensitivity = 30.0f;
    public float gravity = -9.8f;
    public float WaterHeight = 15.5f;

    [Header("Camera")]
    public GameObject cam;
    public bool webGLRightClickRotation = true;

    [Header("Audio")]
    public AudioSource runAudio; // Assign the AudioSource with your running clip in Inspector

    private CharacterController character;
    private Animator animator;
    private float velocityY = 0f;

    void Start()
    {
        character = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        // CharacterController slope/step setup
        character.slopeLimit = 45f;  // Maximum slope player can walk on
        character.stepOffset = 0.3f; // How high player can step over obstacles

        if (Application.isEditor)
        {
            webGLRightClickRotation = false;
            sensitivity *= 1.5f;
        }

        if (runAudio == null)
            Debug.LogWarning("Run AudioSource is not assigned!");
    }

    void Update()
    {
        // 1️⃣ Get input
        float moveFB = Input.GetAxis("Vertical") * speed;
        float moveLR = Input.GetAxis("Horizontal") * speed;

        float rotX = Input.GetAxis("Mouse X") * sensitivity;
        float rotY = Input.GetAxis("Mouse Y") * sensitivity;

        // 2️⃣ Gravity & water height
        CheckForWaterHeight();

        if (character.isGrounded)
            velocityY = -0.5f; // small downward force to stick to ground
        else
            velocityY += gravity * Time.deltaTime;

        // 3️⃣ Movement vector
        Vector3 move = new Vector3(moveLR, 0f, moveFB);

        // Normalize diagonal movement
        if (move.magnitude > speed)
            move = move.normalized * speed;

        Vector3 movement = transform.rotation * move + Vector3.up * velocityY;
        character.Move(movement * Time.deltaTime);

        // 4️⃣ Rotate camera
        if (webGLRightClickRotation)
        {
            if (Input.GetKey(KeyCode.Mouse0))
                CameraRotation(cam, rotX, rotY);
        }
        else
            CameraRotation(cam, rotX, rotY);

        // 5️⃣ Running detection (supports diagonal movement)
        bool isRunning = move.magnitude > 0.1f && character.isGrounded;

        // 6️⃣ Animator
        if (animator != null)
            animator.SetBool("isRunning", isRunning);

        // 7️⃣ Running audio
        if (runAudio != null)
        {
            if (isRunning)
            {
                if (!runAudio.isPlaying)
                    runAudio.Play();
            }
            else
            {
                if (runAudio.isPlaying)
                    runAudio.Stop();
            }
        }
    }

    // ======= NEW: Trigger Player Dance =======
    public void Dance()
{
    if (animator != null)
    {
        animator.SetTrigger("Dance"); // Make sure "Dance" trigger exists in Animator
        animator.SetBool("isRunning", false); // Stop running animation
    }
    }
    void CheckForWaterHeight()
    {
        if (transform.position.y < WaterHeight)
            gravity = 0f;
        else
            gravity = -9.8f;
    }

    void CameraRotation(GameObject cam, float rotX, float rotY)
    {
        transform.Rotate(0, rotX * Time.deltaTime, 0);
        cam.transform.Rotate(-rotY * Time.deltaTime, 0, 0);
    }
}
