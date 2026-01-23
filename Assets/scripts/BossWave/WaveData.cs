using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Enemy/Wave Data")]
public class WaveData : ScriptableObject
{
    public List<Wave> waves;
}

[System.Serializable]
public class Wave
{
    public string waveName;
    public List<SpawnInfo> spawnInfos;
}

[System.Serializable]
public class SpawnInfo
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
}
