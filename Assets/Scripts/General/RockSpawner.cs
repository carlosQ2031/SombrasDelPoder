using UnityEngine;
using System.Collections.Generic;

public class RockSpawner : MonoBehaviour
{
    public GameObject rockPrefab;
    public float spawnInterval = 2f;

    public Vector2 spawnAreaMin;
    public Vector2 spawnAreaMax;

    private float timer;

    public static List<Vector3Int> posicionesRoca = new List<Vector3Int>();

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnRock();
        }
    }

    void SpawnRock()
    {
        float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float y = Random.Range(spawnAreaMin.y, spawnAreaMax.y);

        Instantiate(rockPrefab, new Vector2(x, y), Quaternion.identity);
    }
}
