using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public Transform player;

    public float spawnDistance = 50f;
    public float spawnInterval = 2f;

    public float minY = -2f;
    public float maxY = 2f;

    void Start()
    {
        InvokeRepeating(
            nameof(SpawnPipe),
            1f,
            spawnInterval
        );
    }

    void SpawnPipe()
    {
        float y = Random.Range(minY, maxY);

        Vector3 spawnPosition = new Vector3(
            0,
            y,
            player.position.z + spawnDistance
        );

        Instantiate(
            pipePrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}