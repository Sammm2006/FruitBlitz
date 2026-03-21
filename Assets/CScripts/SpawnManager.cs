using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] gameObjects;
    public float ySpawnPos = 6f;
    public float[] xSpawnRange = { -2.25f, 2.30f };

    // Time-based spawn reduction
    public float spawnTimeReduction = 2f;
    public float reduceAfterSeconds = 120f; // 2 minutes

    void Start()
    {
        StartCoroutine(BombSpawn());
        StartCoroutine(FruitSpawn());
        StartCoroutine(BadFruitSpawn());
        StartCoroutine(BulletSpawn());
        StartCoroutine(MedkitSpawn());
    }

    IEnumerator BombSpawn()
    {
        float minSpawnTime = 5f;
        float maxSpawnTime = 10f;
        float lastReduceTime = Time.time;

        while (true)
        {
            // Reduce spawn times every 2 minutes
            if (Time.time - lastReduceTime >= reduceAfterSeconds)
            {
                minSpawnTime = Mathf.Max(0.5f, minSpawnTime - spawnTimeReduction);
                maxSpawnTime = Mathf.Max(0.5f, maxSpawnTime - spawnTimeReduction);
                lastReduceTime = Time.time;
            }

            float randomInterval = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(randomInterval);

            Vector3 spawnPosition = new Vector3(Random.Range(xSpawnRange[0], xSpawnRange[1]), ySpawnPos, 0f);
            Instantiate(gameObjects[1], spawnPosition, Quaternion.identity);
        }
    }

    IEnumerator FruitSpawn()
    {
        float minSpawnTime = 3f;
        float maxSpawnTime = 5f;
        float lastReduceTime = Time.time;

        while (true)
        {
            if (Time.time - lastReduceTime >= reduceAfterSeconds)
            {
                minSpawnTime = Mathf.Max(0.5f, minSpawnTime - spawnTimeReduction);
                maxSpawnTime = Mathf.Max(0.5f, maxSpawnTime - spawnTimeReduction);
                lastReduceTime = Time.time;
            }

            float randomInterval = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(randomInterval);

            Vector3 spawnPosition = new Vector3(Random.Range(xSpawnRange[0], xSpawnRange[1]), ySpawnPos, 0f);
            Instantiate(gameObjects[3], spawnPosition, Quaternion.identity);
        }
    }

    IEnumerator BadFruitSpawn()
    {
        float minSpawnTime = 3f;
        float maxSpawnTime = 5f;
        float lastReduceTime = Time.time;

        while (true)
        {
            if (Time.time - lastReduceTime >= reduceAfterSeconds)
            {
                minSpawnTime = Mathf.Max(0.5f, minSpawnTime - spawnTimeReduction);
                maxSpawnTime = Mathf.Max(0.5f, maxSpawnTime - spawnTimeReduction);
                lastReduceTime = Time.time;
            }

            float randomInterval = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(randomInterval);

            Vector3 spawnPosition = new Vector3(Random.Range(xSpawnRange[0], xSpawnRange[1]), ySpawnPos, 0f);
            Instantiate(gameObjects[0], spawnPosition, Quaternion.identity);
        }
    }

    IEnumerator BulletSpawn()
    {
        float minSpawnTime = 3f;
        float maxSpawnTime = 6f;
        float lastReduceTime = Time.time;

        while (true)
        {
            if (Time.time - lastReduceTime >= reduceAfterSeconds)
            {
                minSpawnTime = Mathf.Max(0.5f, minSpawnTime - spawnTimeReduction);
                maxSpawnTime = Mathf.Max(0.5f, maxSpawnTime - spawnTimeReduction);
                lastReduceTime = Time.time;
            }

            float randomInterval = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(randomInterval);

            Vector3 spawnPosition = new Vector3(Random.Range(xSpawnRange[0], xSpawnRange[1]), ySpawnPos, 0f);
            Instantiate(gameObjects[2], spawnPosition, Quaternion.identity);
        }
    }

    IEnumerator MedkitSpawn()
    {
        float minSpawnTime = 40f;
        float maxSpawnTime = 60f;
        float lastReduceTime = Time.time;

        while (true)
        {
            if (Time.time - lastReduceTime >= reduceAfterSeconds)
            {
                minSpawnTime = Mathf.Max(0.5f, minSpawnTime - spawnTimeReduction);
                maxSpawnTime = Mathf.Max(0.5f, maxSpawnTime - spawnTimeReduction);
                lastReduceTime = Time.time;
            }

            float randomInterval = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(randomInterval);

            Vector3 spawnPosition = new Vector3(Random.Range(xSpawnRange[0], xSpawnRange[1]), ySpawnPos, 0f);
            Instantiate(gameObjects[4], spawnPosition, Quaternion.identity);
        }
    }
}
