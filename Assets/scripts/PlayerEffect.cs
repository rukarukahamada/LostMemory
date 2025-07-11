using Unity.VisualScripting;
using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    [SerializeField] Collider coll;
    PlayerAttack playeratt;
    [SerializeField] Enemy_HP_Manager enemyHP;
    int attack;

    [SerializeField] float angle;
    [SerializeField] float maxDi;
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

            var playerPos = transform.position;
            var target = other.transform.position;
            var targetDir = target - playerPos;
            var targetDis = targetDir.magnitude;
            var cosHalf = Mathf.Cos(angle * Mathf.Deg2Rad);

            var playerDir = transform.right * playeratt.transform.localScale.x;
            var innerProduct = Vector2.Dot(playerDir, targetDir.normalized);

            var playerDir2 = transform.up;
            var innerProduct2 = Vector2.Dot(playerDir2, targetDir.normalized);

            if ((innerProduct > cosHalf && targetDis < maxDi) || (innerProduct2 > cosHalf && targetDis < maxDi))
            {
                Debug.Log("hit");
                if (enemyHP == null) { return; }
                enemyHP.HP -= attack;
                enemyHP = null;
            }

        }
    }
}
