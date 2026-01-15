using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Wave Settings")]
    public GameObject enemyPrefab;
    public Transform spawnPoint;  
    public int[] enemiesPerWave = { 1, 2, 3 };  // At least 3 waves
    public float[] waveSpeeds = { 1f, 1.3f, 1.7f };  // Increasing speed per wave
    public float timeBetweenWaves = 3.5f;

    private int currentWave = 0;
    private float waveTimer = 0f;

    void Start()
    {
        if (spawnPoint == null)
        {
            spawnPoint = new GameObject("SpawnPoint").transform;
            spawnPoint.position = new Vector3(9, 0, 0);
        }
        StartCoroutine(SpawnWaves());
    }

    private System.Collections.IEnumerator SpawnWaves()
    {
        while (currentWave < enemiesPerWave.Length)
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            for (int i = 0; i < enemiesPerWave[currentWave]; i++)
            {
                GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                enemy.GetComponent<EnemyController>().moveSpeed = waveSpeeds[currentWave];
                yield return new WaitForSeconds(0.5f);  
            }
            currentWave++;
        }
    }
}