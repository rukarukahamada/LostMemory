using Unity.VisualScripting;
using UnityEngine;

public class EnemyRespawn : MonoBehaviour
{
    public bool ct = false;

    Enemy_HP_Manager hp_manager;

    void Update()
    {
        if (!ct)
        {
            hp_manager = this.GetComponent<Enemy_HP_Manager>();
            hp_manager.EnemyHPSet();
            ct = true;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
}
