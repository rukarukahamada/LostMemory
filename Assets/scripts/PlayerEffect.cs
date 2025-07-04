using Unity.VisualScripting;
using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    [SerializeField] Collider coll;
    PlayerAttack playeratt;
    [SerializeField] Enemy_HP_Manager enemyHP;
    int attack;

    private void Start()
    {
        playeratt = transform.parent.gameObject.GetComponent<PlayerAttack>();
        attack = playeratt.atc_damage;
    }

    private void OnEnable()
    {
        coll.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            coll.enabled=false;
            enemyHP = other.GetComponent<Enemy_HP_Manager>();
            enemyHP.HP -= attack;
            enemyHP = null;
        }
    }
}
