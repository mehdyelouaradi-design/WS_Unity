using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("Path")]
    [SerializeField] private WaypointPath[] _path;

    [Header("Spawn")]
    [SerializeField] private GameObject _prefabToSpawn;
    [SerializeField] private int _enemyCount = 10;
    [SerializeField] private float _spawnInterval = 2f;

    private void Start()
    {
        StartCoroutine(SpawnEnemiesCoroutine());
    }

    private IEnumerator SpawnEnemiesCoroutine()
    {
        for (int i = 0; i < _enemyCount; i++)
        {
            // Spawn enemy
            GameObject instanceEnemy = Instantiate(_prefabToSpawn, Vector3.zero, Quaternion.identity);
            Enemy enemy = instanceEnemy.GetComponent<Enemy>();

            int randomIndex = Random.Range(0, _path.Length);
            enemy.SetPath(_path[randomIndex]);

            yield return new WaitForSeconds(_spawnInterval);
        }
    }
}