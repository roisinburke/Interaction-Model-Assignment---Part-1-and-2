using UnityEngine;
using System.Collections; // Needed for IEnumerator and Coroutines
using System.Collections.Generic; // Needed for List<T>

public class SheepSpawner : MonoBehaviour
{
    // --- DIFFICULTY VARIABLES ---
    public float minimumSpawnDelay = 0.5f;
    public float difficultyIncreaseRate = 0.02f;
    public float baseSheepSpeed = 4f; // The starting runSpeed for a sheep.
    public float speedIncreasePerSecond = 0.5f; // How much faster the sheep gets every second the game runs.

    // --- GENERAL VARIABLES ---
    public bool canSpawn = true;
    public GameObject sheepPrefab;
    public float timeBetweenSpawns; // Existing variable: This is now the STARTING delay.
    public List<Transform> sheepSpawnPositions = new List<Transform>();

    private List<GameObject> sheepList = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    void Update()
    {
        // Difficulty scaling for spawn delay
        if (canSpawn && timeBetweenSpawns > minimumSpawnDelay)
        {
            timeBetweenSpawns -= difficultyIncreaseRate * Time.deltaTime;

            if (timeBetweenSpawns < minimumSpawnDelay)
            {
                timeBetweenSpawns = minimumSpawnDelay;
            }
        }
    }

    private void SpawnSheep()
    {
        // 1. Calculate the current run speed based on game time (Difficulty Scaling)
        float currentRunSpeed = baseSheepSpeed + (Time.time * speedIncreasePerSecond);

        // 2. Determine spawn position and Instantiate the sheep
        Vector3 randomPosition = sheepSpawnPositions[Random.Range(0, sheepSpawnPositions.Count)].position;
        GameObject sheep = Instantiate(sheepPrefab, randomPosition, sheepPrefab.transform.rotation);

        // 3. Get the Sheep component
        Sheep sheepComponent = sheep.GetComponent<Sheep>();

        // 4. Set the dynamic speed
        sheepComponent.runSpeed = currentRunSpeed;

        // 5. Complete setup and tracking
        sheepList.Add(sheep);
        sheepComponent.SetSpawner(this);
    }

    private IEnumerator SpawnRoutine()
    {
        while (canSpawn)
        {
            SpawnSheep();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    public void RemoveSheepFromList(GameObject sheep)
    {
        sheepList.Remove(sheep);
    }

    public void DestroyAllSheep()
    {
        foreach (GameObject sheep in sheepList)
        {
            Destroy(sheep);
        }

        sheepList.Clear();
    }
}