using UnityEngine;

public class SkillColl : MonoBehaviour
{
    [SerializeField] float nockBuck;
    [SerializeField] float mag;
    PlayerAttack playeratt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playeratt = GameObject.Find("player ex").GetComponent<PlayerAttack>();
        if (playeratt == null) Debug.LogError("プレイヤーの名前が変更された恐れがあります");

        var ps = GetComponent<ParticleSystem>().collision;
        ps.colliderForce = nockBuck;
    }

    public void OnParticleCollision(GameObject other)
    {
        Enemy_HP_Manager enemy = other.GetComponent<Enemy_HP_Manager>();
        if (enemy != null)
        {
            int damage = Mathf.FloorToInt(playeratt.atc_damage * mag);
            enemy.HP -= damage;
        }
    }
}
