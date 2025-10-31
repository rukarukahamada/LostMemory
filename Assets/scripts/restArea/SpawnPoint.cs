using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public List<GameObject> EnemyObj = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Spawn()
    {
        var obj = GameObject.FindWithTag("Player");
        restArea restArea = obj.GetComponent<restArea>();
        for(int i = 0;i < restArea.spawnpos.Count;i++)
        {
            Instantiate(EnemyObj[i], restArea.spawnpos[i].position, Quaternion.Euler(0, -90, 0));
        }
    }
}
