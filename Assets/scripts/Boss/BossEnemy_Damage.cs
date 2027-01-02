using UnityEngine;

public class BossEnemy_Damage : MonoBehaviour
{
    [Header("ダメージ対象のエネミー名")]
    public string targetEnemyName;

    [Header("与えるダメージ量")]
    public float damageAmount = 50f;

    void Start()
    {
        Enemy_HP_Manager hp = GetComponent<Enemy_HP_Manager>();

        if (hp != null)
        {
            hp.OnBossDead += DealDamageByName;
        }
    }

    void DealDamageByName()
    {
        GameObject targetObj = GameObject.Find(targetEnemyName);
        if (targetObj == null) return;

        Enemy_HP_Manager targetHP = targetObj.GetComponent<Enemy_HP_Manager>();
        if (targetHP == null) return;

        targetHP.ApplyDamage(damageAmount);
    }
}
