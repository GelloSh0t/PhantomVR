using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TileManager : MonoBehaviour
{
    public GameObject particleEffectPrefab; // Assign the particle effect prefab in the inspector
    public List<GameObject> tiles; // Assign all tile objects in the inspector
    public float timeToStep = 5f; // Adjustable stepping time
    private GameObject activeTile;
    private bool tileActive = false;
    private Dictionary<GameObject, Coroutine> activeCoroutines = new Dictionary<GameObject, Coroutine>();
    private Dictionary<GameObject, GameObject> activeParticles = new Dictionary<GameObject, GameObject>();

    void Start()
    {
        // Optionally, you can start the game automatically or wait for a button press
        // StartCoroutine(ActivateRandomTile());
        // Or you can call BeginGame() from another script or UI button
    }
    public void BeginGame()
    {
        StartCoroutine(ActivateRandomTile());
    }


    private IEnumerator AnimateTileLighting(GameObject tile, bool state, ParticleSystem particle = null)
    {
        Renderer tileRenderer = tile.GetComponent<Renderer>();
        Color[] cycleColors = { Color.red, Color.green, Color.blue, Color.magenta, Color.cyan, Color.yellow };
        float cycleDuration = 0.5f;
        float totalDuration = timeToStep;
        float elapsed = 0f;
        int colorIndex = 0;

        while (elapsed < totalDuration)
        {
            Color startColor = tileRenderer.material.color;
            Color endColor = cycleColors[colorIndex % cycleColors.Length];

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / cycleDuration;
                Color lerpedColor = Color.Lerp(startColor, endColor, t);

                tileRenderer.material.color = lerpedColor;

                // 🔥 Sync particle color
                if (particle != null)
                {
                    var main = particle.main;
                    main.startColor = lerpedColor;
                }

                yield return null;
            }

            elapsed += cycleDuration;
            colorIndex++;
        }

        tileRenderer.material.color = Color.white;
        if (activeCoroutines.ContainsKey(tile))
        {
            activeCoroutines.Remove(tile);
        }
    }

    IEnumerator ActivateRandomTile()
    {
        while (true)
        {
            if (!tileActive)
            {
                // Choose a random tile
                int index = Random.Range(0, tiles.Count);
                activeTile = tiles[index];

                // Light up the tile
                SetTileState(activeTile, true);
                tileActive = true;

                // Track how long tile has been active
                float elapsed = 0f;

                // Wait until either time runs out or tile is stepped on
                while (tileActive && elapsed < timeToStep)
                {
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                // If tile is still active after time runs out, turn it off
                if (tileActive)
                {
                    SetTileState(activeTile, false);
                    tileActive = false;
                }
            }

            yield return null; // Wait until next frame
        }
    }


    public void TileSteppedOn(GameObject steppedTile)
    {
        if (steppedTile == activeTile)
        {
            Debug.Log("Correct Tile Stepped On!");
            SetTileState(activeTile, false);
            tileActive = false;
        }
    }

    private void SetTileState(GameObject tile, bool state)
{
    // Stop existing coroutine for this tile
    if (activeCoroutines.ContainsKey(tile))
    {
        StopCoroutine(activeCoroutines[tile]);
        activeCoroutines.Remove(tile);
    }

    // If turning off, destroy any particle effect immediately
    if (!state && activeParticles.ContainsKey(tile))
    {
        Destroy(activeParticles[tile]);
        activeParticles.Remove(tile);
    }

    if (state)
    {
        Vector3 center = tile.GetComponent<Renderer>().bounds.center;
        GameObject effect = Instantiate(
            particleEffectPrefab,
            center + Vector3.up * 0.1f,
            Quaternion.LookRotation(Vector3.up)
        );

        // Track the particle so we can destroy it early later
        activeParticles[tile] = effect;

        ParticleSystem ps = effect.GetComponent<ParticleSystem>();
        Coroutine newCoroutine = StartCoroutine(AnimateTileLighting(tile, true, ps));
        activeCoroutines[tile] = newCoroutine;

        Destroy(effect, timeToStep); // fallback if tile never stepped on
    }
    else
    {
        Coroutine newCoroutine = StartCoroutine(AnimateTileLighting(tile, false));
        activeCoroutines[tile] = newCoroutine;
    }
}



    void Awake()
    {
        tiles = new List<GameObject>(GameObject.FindGameObjectsWithTag("Tile"));
    }

}
