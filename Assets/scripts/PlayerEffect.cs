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

    [SerializeField, Header("‘O•û‚É“–‚½‚è”»’è")] bool front;
    [SerializeField, Header("ã•ûŒü‚É“–‚½‚è”»’è")] bool top;
    [SerializeField, Header("‘S‘Ì‚É‚É“–‚½‚è”»’è")] bool all;
    private void Start()
    {
        playeratt = transform.root.gameObject.GetComponent<PlayerAttack>();
        attack = playeratt.atc_damage;
    }

    private void OnEnable()
    {
        coll.enabled = true;
        if (all)
        {
            float a = 0.5f * transform.parent.localScale.x;
            transform.localScale = new Vector3(a, 0.5f, 0.5f);
        }
            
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

            float innerProduct1 = 0f;
            float innerProduct2 = 0f;

            if (front)
            {
                var playerDir = transform.right * playeratt.transform.localScale.x;
                innerProduct1 = Vector2.Dot(playerDir, targetDir.normalized);
            }

            if (top)
            {
                var playerDir2 = transform.up;
                innerProduct2 = Vector2.Dot(playerDir2, targetDir.normalized);
            }

            if ((innerProduct1 > cosHalf && targetDis < maxDi) || (innerProduct2 > cosHalf && targetDis < maxDi))
            {
                Debug.Log("hit");
                enemyHP.HP -= attack;
                enemyHP = null;
            }

            if (all)
            {
                Debug.Log("hit");
                enemyHP.HP -= attack;
                enemyHP = null;
            }

        }
    }
}
