using UnityEngine;

public class GirlFollowPlayer : MonoBehaviour
{
    public Transform player;
    public bool follow = false;
    public float speed = 10f;
    public float stoppingDistance = 2f;

    private Animator animator;
    private float groundY; // Y position to keep her above ground

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
        }
        else
        {
            Debug.LogWarning("Animator not found on Girl or its children!");
        }

        groundY = transform.position.y;
    }

    void Update()
    {
        if (animator == null || !follow || player == null)
        {
            if (animator != null)
            {
                animator.SetBool("isRescued", false);
                animator.SetFloat("Speed", 0f);
            }
            return;
        }

        // Move towards player
        Vector3 targetPos = player.position - player.forward * stoppingDistance;
        targetPos.y = groundY;

        float distance = Vector3.Distance(transform.position, targetPos);

        if (distance > 0.1f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                speed * Time.deltaTime
            );

            // Rotate towards player
            Vector3 lookDir = player.position - transform.position;
            lookDir.y = 0;
            if (lookDir != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 6f);
            }

            // Walking animation
            animator.SetBool("isRescued", true);
            animator.SetFloat("Speed", 1f);
        }
        else
        {
            animator.SetFloat("Speed", 0f);
        }
    }

    // ======= NEW: Trigger Dance =======
    public void Dance()
    {
        if (animator != null)
        {
            animator.SetTrigger("Dance");  // This will play the dance animation
            animator.SetBool("isRescued", false); // stop walking animation
            animator.SetFloat("Speed", 0f); // stop movement animation
        }
    }
}