
//COUSIN Pierre

using System;
using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("Path")]
    [SerializeField] private WaypointPath[] _path;

    [Header("Waves")]
    [Tooltip("Waves are played in order: WaveData01, WaveData02...")]
    [SerializeField] private WaveData[] _waves;
    [SerializeField] private float _timeBetweenWaves = 3f;

    public int CurrentWaveNumber { get; private set; }   
    public int EnemiesAlive { get; private set; }

    
    public event Action<int> OnWaveStarted;     
    public event Action<int> OnWaveCleared;     
    public event Action OnAllWavesCompleted;

    private void Start()
    {
        StartCoroutine(WavesCoroutine());
    }

    private IEnumerator WavesCoroutine()
    {
        for (int i = 0; i < _waves.Length; i++)
        {
            if (_waves[i] == null) continue;

            CurrentWaveNumber = i + 1;
            OnWaveStarted?.Invoke(CurrentWaveNumber);
            Debug.Log($"Wave {CurrentWaveNumber} : {_waves[i].NumberEnemyToSpawn} enemies");

            
            yield return StartCoroutine(SpawnEnemiesCoroutine(_waves[i]));

            
            yield return new WaitUntil(() => EnemiesAlive <= 0);

            OnWaveCleared?.Invoke(CurrentWaveNumber);
            Debug.Log($"Wave {CurrentWaveNumber} cleared!");

            
            if (i < _waves.Length - 1)
                yield return new WaitForSeconds(_timeBetweenWaves);
        }

        OnAllWavesCompleted?.Invoke();
        Debug.Log("All waves completed!");
    }

    private IEnumerator SpawnEnemiesCoroutine(WaveData wave)
    {
        for (int i = 0; i < wave.NumberEnemyToSpawn; i++)
        {
            GameObject prefab = wave.PrefabToSpawn[i];
            if (prefab == null) continue;

            
            GameObject instanceEnemy = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            Enemy enemy = instanceEnemy.GetComponent<Enemy>();

            
            int randomIndex = UnityEngine.Random.Range(0, _path.Length);
            enemy.SetPath(_path[randomIndex]);

            
            WaveEnemy tracker = instanceEnemy.GetComponent<WaveEnemy>();
            if (tracker == null) tracker = instanceEnemy.AddComponent<WaveEnemy>();
            tracker.Init(this);
            EnemiesAlive++;

            yield return new WaitForSeconds(wave.SpawnIntervalInSeconds);
        }
    }

    public void NotifyEnemyDied()
    {
        EnemiesAlive = Mathf.Max(0, EnemiesAlive - 1);
    }

    [Header("Shortcut Paths (Enemy lourd)")]
    [Tooltip("Ordre de passage : 1er zone jaune -> Element 0, 2ème zone -> Element 1...")]
    [SerializeField] private WaypointPath[] _shortcutPaths;

    public int ShortcutCount => _shortcutPaths == null ? 0 : _shortcutPaths.Length;
    public WaypointPath GetShortcutPath(int index)
    {
        if (_shortcutPaths == null || index < 0 || index >= _shortcutPaths.Length) return null;
        return _shortcutPaths[index];
    }
    
}    