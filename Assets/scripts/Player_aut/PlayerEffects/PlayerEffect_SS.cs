using System.Collections;
using UnityEngine;

public class PlayerEffect_SS : MonoBehaviour
{
    [SerializeField, Header("UŒ‚‚Ìí—Ş"), Tooltip("0:’Êí‚È‚Ç 1:‹ó’†UŒ‚ 2:‰ñ”ğUŒ‚ 3:ƒ^ƒbƒNƒ‹")] bool[] attackType = new bool[4];
    [SerializeField,Header("“–‚½‚è”»’è‚ªæ‚ê‚é‹——£")] float distance;
    [SerializeField,Header("“–‚½‚è”»’è‚ªæ‚ê‚éŠp“x")] float angle;
    [SerializeField, Header("ƒ_ƒ[ƒW”{—¦")] float magni;
    [SerializeField, Header("‘Ï‹v’l‚ğŒ¸‚ç‚·”’l")] int damage;
    [SerializeField, Header("SP‚ğŒ¸‚ç‚·”’l")] float downSP;
    public float DownSp => downSP;

    PlayerAttackSS playeratt;
    WeaponLife wl;
    int attack;

    private void Awake()
    {
        int i = 0;
        foreach (var type in attackType)
            if (type)
                i++;
        if (i > 1)
            Debug.LogError("‘I‚×‚é“¹‚Íˆê‚ÂA" + gameObject.name + " ‚ÌˆÓv‚ğ¦‚¹");

        GameObject player = transform.root.gameObject;
        playeratt = player.GetComponent<PlayerAttackSS>();
        wl = player.GetComponent<WeaponLife>();
        if (attackType[3])
        {
            damage = 0;
            downSP = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Enemy_HP_Manager enemyHP = other.gameObject.GetComponent<Enemy_HP_Manager>();
            attack = Mathf.FloorToInt(playeratt.atc_damage * magni);

            if (attackType[3])
            {
                HitEnemy(enemyHP);
                return;
            }

            var targetDistance = enemyHP.transform.position - playeratt.transform.position;
            if (targetDistance.magnitude > distance) return;

            var targetAngle = Mathf.Cos(angle * Mathf.Deg2Rad);

            if (attackType[0])
                NormalAttack(targetDistance, targetAngle, enemyHP);
            if (attackType[1])
                StartCoroutine(AirAttack(targetDistance, targetAngle, enemyHP));
            if (attackType[2])
                StartCoroutine(RotAttack(targetDistance, targetAngle, enemyHP));

        }
    }

    //’ÊíUŒ‚ 1-2-3’i–Ú
    void NormalAttack(Vector3 dis, float angle, Enemy_HP_Manager enemy)
    {
        var dot = Vector2.Dot(playeratt.transform.right, dis.normalized) * playeratt.transform.localScale.x;

        if (dot > angle)
            HitEnemy(enemy);
    }

    //‹ó’†UŒ‚
    IEnumerator AirAttack(Vector3 dis, float angle, Enemy_HP_Manager enemy)
    {
        var dot = Vector2.Dot(playeratt.transform.right, dis.normalized) * playeratt.transform.localScale.x;
        if (dot > angle) 
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);

        dot = Vector2.Dot(playeratt.transform.up * -1, dis.normalized) * playeratt.transform.localScale.x;
        if (dot > angle) 
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);

        dot = Vector2.Dot(playeratt.transform.right * -1, dis.normalized) * playeratt.transform.localScale.x;
        if (dot > angle) 
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);

        dot = Vector2.Dot(playeratt.transform.up, dis.normalized) * playeratt.transform.localScale.x;
        if (dot > angle) 
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);

        dot = Vector2.Dot(playeratt.transform.right, dis.normalized) * playeratt.transform.localScale.x;
        if (dot > angle) 
        {
            HitEnemy(enemy);
            yield break;
        }
    }

    //‰ñ”ğUŒ‚
    IEnumerator RotAttack(Vector3 dis, float angle, Enemy_HP_Manager enemy)
    {
        var dot = Vector2.Dot(playeratt.transform.right, dis.normalized) * playeratt.transform.localScale.x;
        if (dot > angle)
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);


        dot = Vector2.Dot(playeratt.transform.right * -1, dis.normalized) * playeratt.transform.localScale.x;
        if (dot > angle)
            HitEnemy(enemy);
    }

    void HitEnemy(Enemy_HP_Manager enemy)
    {
        enemy.HP -= attack;
        wl.UseWeapon(damage);
    }
}
