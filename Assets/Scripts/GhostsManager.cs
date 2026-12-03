using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostsManager : MonoBehaviour
{
    public GameObject[] ghostPrefab;
    public Transform[] ghostSpawnPoints;

    public float interval = 30f;
    public float ghostDuration = 5f;

    public Transform player;
    public float disappearDistance = 3f;

    private GameObject currentGhost;

    private List<int> availableLocations = new List<int>();

    private bool canGhostAppear = true;
    private int lastGhost = -1;
    public float nextAppearance;

    void Start()
    {
        nextAppearance = Time.time + interval;
    }

    void Update()
    {
        // Check if the ghost should disappear
        if (currentGhost != null && player != null)
        {
            float distance = Vector3.Distance(
                player.position,
                currentGhost.transform.position
            );

            if (distance <= disappearDistance)
            {
                DestroyGhost();
            }
        }
    }

    IEnumerator GhostDuration()
    {
        yield return new WaitForSeconds(ghostDuration);

        DestroyGhost();
    }

    public void TriggerGhost()
    {
        if (!canGhostAppear || currentGhost != null)
            return;

        if (Time.time < nextAppearance)
            return;

        SpawnGhost();

        nextAppearance = Time.time + interval;

        if (currentGhost != null)
        {
            StartCoroutine(GhostDuration());
        }
    }

    void SpawnGhost()
    {
        if (ghostSpawnPoints.Length == 0 || ghostPrefab.Length == 0)
            return;

        int ghostIndex;

        do
        {
            ghostIndex = Random.Range(0, ghostPrefab.Length);
        }
        while (ghostPrefab.Length > 1 &&
               ghostIndex == lastGhost);

        lastGhost = ghostIndex;

        if (availableLocations.Count == 0)
        {
            for (int i = 0; i < ghostSpawnPoints.Length; i++)
            {
                availableLocations.Add(i);
            }
        }

        int randomIndex = Random.Range(
            0, availableLocations.Count
        );

        int locationIndex = availableLocations[randomIndex];

        availableLocations.RemoveAt(randomIndex);

        currentGhost = Instantiate(
            ghostPrefab[ghostIndex],
            ghostSpawnPoints[locationIndex].position,
            ghostSpawnPoints[locationIndex].rotation
        );
    }

    void DestroyGhost()
    {
        if (currentGhost != null)
        {
            Destroy(currentGhost);
            currentGhost = null;
        }
    }
}