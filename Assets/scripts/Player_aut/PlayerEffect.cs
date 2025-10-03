using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static Player_SP_Manager;

public class PlayerEffect : MonoBehaviour
{
    [SerializeField] Collider coll;
    PlayerAttack playeratt;
    [SerializeField] Enemy_HP_Manager enemyHP;
    int attack;

    [SerializeField] float angle;
    [SerializeField] float maxDi;

    [SerializeField, Header("ダメージ倍率")] float magni = 1f;
    [SerializeField, Header("前方に当たり判定")] bool front;
    [SerializeField, Header("上方向に当たり判定")] bool top;
    [SerializeField, Header("全体にに当たり判定")] bool all;
    [SerializeField, Header("ダッシュ攻撃である")] bool dash;
    [SerializeField, Header("耐久値を減らす処理")] WeaponLife wl;
    [SerializeField, Header("耐久値を減らす数値")] int damage;
    [SerializeField, Header("SPを減らす数値")] float downSP;

    float timer;

    Player_SP_Manager PSM;

    private ExampleModel model;

    private void Start()
    {
        GameObject SpMana = GameObject.Find("Player_SP_Manager");
        Debug.Log(SpMana.name);
        if (SpMana != null)
            PSM = SpMana.GetComponent<Player_SP_Manager>();

        if (magni < 0) magni = 1;
        if (damage == 0) damage = 1;
        playeratt = transform.root.gameObject.GetComponent<PlayerAttack>();
        attack = Mathf.FloorToInt(playeratt.atc_damage * magni);

        model = new ExampleModel(gameObject);
    }

    private void OnEnable()
    {
        coll.enabled = true;
        if (PSM != null)
            model.Decrement(downSP);
        if (all)
        {
            float a = 0.5f * transform.root.localScale.x;
            transform.localScale = new Vector3(a, 0.5f, 0.5f);
        }
        if (dash)
            timer = 0;
    }

    private void Update()
    {
        if (dash)
        {
            timer += Time.deltaTime;
            if (timer >= playeratt.dashtime)
                coll.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            if (!dash)
                coll.enabled = false;
            enemyHP = other.GetComponent<Enemy_HP_Manager>();

            var targetDir = other.transform.position - transform.position;
            var targetDis = targetDir.magnitude;
            var cosHalf = Mathf.Cos(angle * Mathf.Deg2Rad);

            float innerProduct1 = 0f;
            float innerProduct2 = 0f;

            if (all) 
                Damage();
            else
            {
                if (front || dash)
                    innerProduct1 = Vector2.Dot(transform.right * playeratt.transform.localScale.x, targetDir.normalized);

                if (top)
                    innerProduct2 = Vector2.Dot(transform.up, targetDir.normalized);

                if ((innerProduct1 > cosHalf && targetDis < maxDi) || (innerProduct2 > cosHalf && targetDis < maxDi))
                    Damage();
            }
        }
    }

    void Damage()
    {
        Debug.Log("hit");
        enemyHP.HP -= attack;
        enemyHP = null;
        wl.UseWeapon(damage);
    }
}
