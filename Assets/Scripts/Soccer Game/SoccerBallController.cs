using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoccerBallController : MonoBehaviour
{
    public float kickForce = 10f; // Force applied to the ball
    private Rigidbody ballRigidbody;

    private void Start()
    {
        ballRigidbody = GetComponent<Rigidbody>();
        if (ballRigidbody == null)
        {
            Debug.LogError("Rigidbody not found on the SoccerBall!");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PlayerFoot")) // Assuming the player's foot is tagged
        {
            Vector3 kickDirection = (transform.position - collision.contacts[0].point).normalized; // Direction away from the collision point
            ballRigidbody.AddForce(kickDirection * kickForce, ForceMode.Impulse);
            Debug.Log("Ball kicked!");
        }
    }
}
