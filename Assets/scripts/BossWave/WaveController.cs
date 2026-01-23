using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Overlays;

public class WaveController : MonoBehaviour
{
    public WaveData waveData;

    private int currentWaveIndex = 0;
    private List<GameObject> aliveEnemies = new List<GameObject>();

    public void StartWave()
    {
        currentWaveIndex = 0;
        SpawnCurrentWave();
    }

    void SpawnCurrentWave()
    {
        if (currentWaveIndex >= waveData.waves.Count) return;

        foreach (var info in waveData.waves[currentWaveIndex].spawnInfos)
        {
            GameObject enemy = Instantiate(
                info.enemyPrefab,
                info.spawnPoint.position,
                info.spawnPoint.rotation
            );

            aliveEnemies.Add(enemy);
        }
    }

    void Update()
    {
        if (aliveEnemies.Count == 0 && currentWaveIndex < waveData.waves.Count)
        {
            currentWaveIndex++;
            SpawnCurrentWave();
        }
    }

    public void EndWave()
    {
        foreach (var enemy in aliveEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }

        aliveEnemies.Clear();
        currentWaveIndex = 0;
    }

    public void NotifyEnemyDead(GameObject enemy)
    {
        aliveEnemies.Remove(enemy);
    }
}
