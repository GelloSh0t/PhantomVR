using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalTracker : MonoBehaviour
{
    private ScoreDisplay scoreDisplay;

    private void Start()
    {
        scoreDisplay = FindObjectOfType<ScoreDisplay>();
        if (scoreDisplay == null)
        {
            Debug.LogError("ScoreDisplay not found in the scene!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger entered by: {other.name}");
        if (other.CompareTag("SoccerBall"))
        {
            scoreDisplay.IncrementScore();
            RespawnBall(other.gameObject);
        }
    }

    private void RespawnBall(GameObject ball)
    {
        Debug.Log("Respawning ball...");
        Vector3 spawnPoint = new Vector3(0.028f, 0.085f, -7.35f); // Adjust to your scene setup
        ball.transform.position = spawnPoint;

        Rigidbody ballRigidbody = ball.GetComponent<Rigidbody>();
        if (ballRigidbody != null)
        {
            ballRigidbody.velocity = Vector3.zero;
            ballRigidbody.angularVelocity = Vector3.zero;
        }
    }
}

