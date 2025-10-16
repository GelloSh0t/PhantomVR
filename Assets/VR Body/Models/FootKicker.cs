using UnityEngine;

public class FootKicker : MonoBehaviour
{
    public float dribbleSpeedThreshold = 0.5f; // Speed for dribbling
    public float kickSpeedThreshold = 2.0f; // Minimum speed for a kick
    public float dribbleForce = 3f; // Force for dribbling
    public float kickForce = 10f; // Force for kicking
    public Vector3 kickDirection = Vector3.forward; // Default direction for kicking

    private Rigidbody footRigidbody;

    private void Start()
    {
        // Ensure the foot has a Rigidbody to track velocity
        footRigidbody = GetComponent<Rigidbody>();
        if (footRigidbody == null)
        {
            Debug.LogError("Foot GameObject must have a Rigidbody component.");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collider hit a soccer ball
        if (collision.gameObject.CompareTag("SoccerBall"))
        {
            // Get the ball's Rigidbody
            Rigidbody ballRigidbody = collision.gameObject.GetComponent<Rigidbody>();

            if (ballRigidbody != null && footRigidbody != null)
            {
                // Get the foot's speed
                float footSpeed = footRigidbody.velocity.magnitude;

                // Determine if it's a dribble or a kick based on speed
                if (footSpeed >= kickSpeedThreshold)
                {
                    // Kick the ball
                    Vector3 direction = (collision.transform.position - transform.position).normalized + kickDirection;
                    ballRigidbody.AddForce(direction * kickForce, ForceMode.Impulse);
                    Debug.Log("Kick! Foot speed: " + footSpeed);
                }
                else if (footSpeed >= dribbleSpeedThreshold)
                {
                    // Dribble the ball
                    Vector3 direction = (collision.transform.position - transform.position).normalized;
                    ballRigidbody.AddForce(direction * dribbleForce, ForceMode.Impulse);
                    Debug.Log("Dribble! Foot speed: " + footSpeed);
                }
                else
                {
                    Debug.Log("Foot not moving fast enough to interact with the ball.");
                }
            }
        }
    }
}


