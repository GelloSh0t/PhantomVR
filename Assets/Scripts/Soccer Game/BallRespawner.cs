using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallRespawner : MonoBehaviour
{
    public Transform ballSpawnPoint; // Set the default spawn position in the Inspector
    private GameObject soccerBall;

    private void Start()
    {
        soccerBall = GameObject.FindGameObjectWithTag("SoccerBall");
        if (soccerBall == null)
        {
            Debug.LogError("No object tagged as 'SoccerBall' found!");
        }

        GoalArea.OnGoalScored += RespawnBall; // Subscribe to the goal event
    }

    private void OnDestroy()
    {
        GoalArea.OnGoalScored -= RespawnBall; // Unsubscribe to avoid errors on scene unload
    }

    private void RespawnBall()
    {
        Debug.Log("Respawning ball...");
        if (soccerBall != null && ballSpawnPoint != null)
        {
            soccerBall.transform.position = ballSpawnPoint.position;

            Rigidbody ballRigidbody = soccerBall.GetComponent<Rigidbody>();
            if (ballRigidbody != null)
            {
                ballRigidbody.velocity = Vector3.zero;
                ballRigidbody.angularVelocity = Vector3.zero;
            }
        }
    }
}
