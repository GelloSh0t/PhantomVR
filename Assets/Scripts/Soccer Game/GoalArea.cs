using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class GoalArea : MonoBehaviour
{
    public static event Action OnGoalScored; // Event triggered when a goal is scored

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger entered by: {other.name}");
        if (other.CompareTag("SoccerBall"))
        {
            OnGoalScored?.Invoke(); // Trigger the goal event
        }
    }
}

