using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    public float waveInterval, waveDuration;
    public float spawnInterval;
    public float timer, waveTimer, durationTimer;
    
    

    private void Start()
    {
        timer = 0;
        waveTimer = 10;
        durationTimer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        waveTimer += Time.deltaTime;

        if (waveTimer < waveInterval)
            return;

        durationTimer += Time.deltaTime;

        if (durationTimer > waveDuration)
        {
            durationTimer = 0;
            waveTimer = 0;
            return;
        }
        
        if (timer > spawnInterval)
        {
            timer = 0;
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
}
