using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    // This variable holds the enemy prefab that will be instantiated at the spawn points
    public GameObject spawnEnemyPrefab;
    // This array holds the transform components of the spawn points where enemies will be spawned
    public Transform[] spawnPoints;

    // Update is called once per frame
    void Start()
    {
        SpawnEnemies();
    }

    // This method spawns enemies at the defined spawn points
    void SpawnEnemies()
    {
        //  Loop through each spawn point and instantiate an enemy prefab at that location
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            // Generate a random position within the defined range
            Instantiate(
                spawnEnemyPrefab,
                spawnPoints[i].position,
                Quaternion.identity
            );
        }
    }
}