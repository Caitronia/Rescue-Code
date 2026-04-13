using UnityEngine;

public class AlienRoamSimple : MonoBehaviour
{
    public float roamRadius = 5f;       // Radius around initial position
    public float moveSpeed = 3f;        // Speed of alien
    public float waitTime = 0.1f;         // Wait before picking new target

    private Vector3 startPos;           // Initial position
    private Vector3 targetPos;          // Current destination
    private bool moving = false;

    void Start()
    {
        startPos = transform.position;
        PickNewTarget();
    }

    void Update()
    {
        if (moving)
        {
            // Move towards target
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            // Check if reached
            if (Vector3.Distance(transform.position, targetPos) < 0.1f)
            {
                moving = false;
                Invoke(nameof(PickNewTarget), waitTime);
            }
        }
    }

    void PickNewTarget()
    {
        // Random point inside radius
        Vector2 randomCircle = Random.insideUnitCircle * roamRadius;
        targetPos = startPos + new Vector3(randomCircle.x, 0, randomCircle.y);
        moving = true;
    }
}