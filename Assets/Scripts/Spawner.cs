using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject kubas;
    public int count = 5;
    public float radius = 5;
    public float spawnInterval = 2.0f;

    void Start()
    {
        InvokeRepeating("SpawnWave", 0f, spawnInterval);
    }

    void SpawnWave()
    {
        var angle = 360f / count;
        for (float i = 0; i < 360; i += angle)
        {
            var x = radius * Mathf.Cos(i * Mathf.Deg2Rad);
            var y = radius * Mathf.Sin(i * Mathf.Deg2Rad);

            Instantiate(kubas, new Vector2(x, y), Quaternion.identity, transform);
        }
        count++;
    }
}