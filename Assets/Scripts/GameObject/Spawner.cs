using UnityEngine;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject spawnObject = null;
    public Transform spawnPoint;
    public float spawnInterval = 3f;
    public int maxActiveGameObjects = 3;
    public bool canSpawn = true;
    public bool autoSpawn = true;

    private float spawnTimer;
    private List<GameObject> spawnedObjects = new();

    /// <summary>
    /// Initialize Spawner
    /// </summary>
    void Start()
    {
        if(spawnPoint == null) spawnPoint = transform;

        if(canSpawn) Spawn();

        spawnTimer = spawnInterval;
    }

    /// <summary>
    /// Update spawn timer and objects
    /// </summary>
    void Update()
    {
        if(!autoSpawn || !canSpawn || spawnObject == null) return;

        ClearObjectList();

        if(maxActiveGameObjects > 0 && spawnedObjects.Count >= maxActiveGameObjects) return;

        spawnTimer -= Time.deltaTime;

        if(spawnTimer <= 0f)
        {
            Spawn();
            spawnTimer = spawnInterval;
        }
    }

    /// <summary>
    /// Clears the list of spawned objects, removing any that are null.
    /// </summary>
    void ClearObjectList()
    {
        spawnedObjects.RemoveAll(go => go == null);
    }

    /// <summary>
    /// Spawns the default game object.
    /// </summary>
    public void Spawn()
    {
        Spawn(spawnObject);
    }

    /// <summary>
    /// Spawn the game object 
    /// </summary>
    public void Spawn(GameObject gameObject)
    {
        if (gameObject == null || spawnPoint == null) return;

        ClearObjectList();
        if(maxActiveGameObjects > 0 && spawnedObjects.Count >= maxActiveGameObjects) return;

        GameObject newObject = Instantiate(gameObject, spawnPoint.position, spawnPoint.rotation);
        spawnedObjects.Add(newObject);
    }
}
