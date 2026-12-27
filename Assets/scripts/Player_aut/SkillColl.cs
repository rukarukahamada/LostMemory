using UnityEngine;

/// <summary>
/// 斬撃のパーティクルのダメージ処理
/// </summary>
public class SkillColl : MonoBehaviour
{
    [SerializeField] float nockBuck;
    [SerializeField] float mag;
    PlayerAttack playerAttack;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerAttack = GameObject.Find("player ex").GetComponent<PlayerAttack>();
        if (playerAttack == null) Debug.LogError("プレイヤーの名前が変更された恐れがあります");

        var ps = GetComponent<ParticleSystem>().collision;
        ps.colliderForce = nockBuck;
    }

    /// <summary>
    /// パーティクルが何かに当たったら呼び出される
    /// </summary>
    /// <param name="other">当たったオブジェクト</param>
    public void OnParticleCollision(GameObject other)
    {
        Enemy_HP_Manager enemy = other.GetComponent<Enemy_HP_Manager>();
        if (enemy != null)
        {
            int damage = Mathf.FloorToInt(playerAttack.atc_damage * mag);
            enemy.HP -= damage;
        }
    }
}
