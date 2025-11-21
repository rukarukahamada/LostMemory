using UnityEngine;

public class BossHP: MonoBehaviour
{
    public float maxHP = 1000;
    private float currentHP;

    [SerializeField] private BossHPBar hpBar;

    void Start()
    {
        currentHP = maxHP;
        hpBar.SetMaxHP(maxHP);
    }

    // ダメージを受けた際にHPを更新
    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        hpBar.SetHP(currentHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        hpBar.SetHP(0);  // 死亡時にはHPを0に
        Destroy(gameObject);  // ボスオブジェクトを削除
    }
}
