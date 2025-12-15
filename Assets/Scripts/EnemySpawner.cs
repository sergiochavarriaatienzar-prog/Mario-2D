using System.Collections;
using UnityEngine;
using static UnityEditor.PlayerSettings;
using static UnityEngine.Rendering.DebugUI.Table;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnDelay = 2f;
    [SerializeField] private int enemiesPerWave = 10;
    public Transform[] sceneMoveSpots;

    void Start()
    {
        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

            EnemyScript enemyScript = enemy.GetComponent<EnemyScript>();
            enemyScript.SetMoveSpots(sceneMoveSpots);

            yield return new WaitForSeconds(spawnDelay);
        }
    }
}
