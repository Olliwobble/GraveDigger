using System.Collections;
using UnityEngine;

public class GhostManager : MonoBehaviour
{
    public GameObject[] ghostPrefabs;
    public Transform[] ghostSpawnPoints;
    public float spawnInterval = 30f;

    private GameObject currentGhost;
    private int lastSpawnPos = -1;
    public Transform player;
    public float disappearDistance = 1f;

    void Start()
    {
        StartCoroutine(SpawnGhosts());
    }

    IEnumerator SpawnGhosts()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnGhosts();

        }
    }

    public void SpawnGhost()
    {
        int randomSpawnPos = Random.Range(0, ghostSpawnPoints.Length);

        while (randomSpawnPos == lastSpawnPos && ghostSpawnPoints.Length > 1)
        {
            randomSpawnPos = Random.Range(0, ghostSpawnPoints.Length);
        }

        lastSpawnPos = randomSpawnPos;

        if (currentGhost != null)
        {
            Destroy(currentGhost);
        }

        GameObject randomGhost = ghostPrefabs[Random.Range(0, ghostPrefabs.Length)];

        currentGhost = Instantiate(randomGhost, ghostSpawnPoints[randomSpawnPos].position, ghostSpawnPoints[randomSpawnPos].rotation);
        Debug.Log("Ghost has been spawned");
    }

    void Update()
    {
        if (currentGhost != null)
        {
            if (Vector3.Distance(player.position, currentGhost.transform.position) < disappearDistance)
            {
                Destroy(currentGhost);
                currentGhost = null;
            }
        }
    }
}
