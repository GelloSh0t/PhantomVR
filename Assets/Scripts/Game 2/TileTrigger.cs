using UnityEngine;

public class TileTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Object entered tile: {other.name}");

        TileManager manager = FindObjectOfType<TileManager>();
        if (manager != null)
        {
            manager.TileSteppedOn(gameObject);
        }
    }
}

