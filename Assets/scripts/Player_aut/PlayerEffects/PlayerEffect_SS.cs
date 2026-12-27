using System.Collections;
using UnityEngine;

/// <summary>
/// 装備武器が直剣の時に使用する攻撃判定
/// </summary>
public class PlayerEffect_SS : MonoBehaviour
{
    [SerializeField, Header("攻撃の種類"), Tooltip("0:通常など 1:空中攻撃 2:回避攻撃 3:タックル")] bool[] attackType = new bool[4];
    [SerializeField,Header("当たり判定が取れる距離")] float distance;
    [SerializeField,Header("当たり判定が取れる角度")] float angle;
    [SerializeField, Header("ダメージ倍率")] float magni;
    [SerializeField, Header("耐久値を減らす数値")] int damage;
    [SerializeField, Header("SPを減らす数値")] float downSP;
    public float DownSp => downSP;

    PlayerAttackSS playerAttack;
    WeaponLife wl;
    int attack;

    private void Awake()
    {
        int i = 0;
        foreach (var type in attackType)
            if (type)
                i++;
        if (i > 1)
            Debug.LogError("選べる道は一つ、" + gameObject.name + " の意思を示せ");

        GameObject player = transform.root.gameObject;
        playerAttack = player.GetComponent<PlayerAttackSS>();
        wl = player.GetComponent<WeaponLife>();

        //タックルは武器を使用していないので、耐久値を減らさない
        if (attackType[3])
        {
            damage = 0;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))   //敵に攻撃が当たった
        {
            Enemy_HP_Manager enemyHP = other.gameObject.GetComponent<Enemy_HP_Manager>();
            attack = Mathf.FloorToInt(playerAttack.atc_damage * magni);

            //タックルなら
            if (attackType[3])
            {
                HitEnemy(enemyHP);
                return;
            }

            var targetDistance = enemyHP.transform.position - playerAttack.transform.position;
            if (targetDistance.magnitude > distance) return;

            var targetAngle = Mathf.Cos(angle * Mathf.Deg2Rad);

            if (attackType[0])  //通常攻撃
                NormalAttack(targetDistance, targetAngle, enemyHP);
            if (attackType[1])  //空中攻撃
                StartCoroutine(AirAttack(targetDistance, targetAngle, enemyHP));
            if (attackType[2])  //回避攻撃
                StartCoroutine(RotAttack(targetDistance, targetAngle, enemyHP));
        }
    }

    /// <summary>
    /// 通常攻撃
    /// </summary>
    /// <param name="dis">敵との方向</param>
    /// <param name="angle">敵との角度</param>
    /// <param name="enemy">対象</param>
    void NormalAttack(Vector3 dis, float angle, Enemy_HP_Manager enemy)
    {
        var dot = Vector2.Dot(playerAttack.transform.right, dis.normalized) * playerAttack.transform.localScale.x;

        if (dot > angle)
            HitEnemy(enemy);
    }

    /// <summary>
    /// 空中攻撃    回転攻撃　順番に　右　下　左　上　右　に判定を順番出す
    /// </summary>
    /// <param name="dis">敵との方向</param>
    /// <param name="angle">敵との角度</param>
    /// <param name="enemy">対象</param>
    IEnumerator AirAttack(Vector3 dis, float angle, Enemy_HP_Manager enemy)
    {
        //右
        var dot = Vector2.Dot(playerAttack.transform.right, dis.normalized) * playerAttack.transform.localScale.x;
        if (dot > angle)
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);
        //下
        dot = Vector2.Dot(-playerAttack.transform.up, dis.normalized) * playerAttack.transform.localScale.x;
        if (dot > angle)
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);
        //左
        dot = Vector2.Dot(-playerAttack.transform.right, dis.normalized) * playerAttack.transform.localScale.x;
        if (dot > angle)
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);
        //上
        dot = Vector2.Dot(playerAttack.transform.up, dis.normalized) * playerAttack.transform.localScale.x;
        if (dot > angle)
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);
        //右
        dot = Vector2.Dot(playerAttack.transform.right, dis.normalized) * playerAttack.transform.localScale.x;
        if (dot > angle)
        {
            HitEnemy(enemy);
            yield break;
        }
    }

    /// <summary>
    /// 回避攻撃    前方・しばらくして後方に斬撃を出す
    /// </summary>
    /// <param name="dis">敵との方向</param>
    /// <param name="angle">敵との角度</param>
    /// <param name="enemy">対象</param>
    IEnumerator RotAttack(Vector3 dis, float angle, Enemy_HP_Manager enemy)
    {
        //前方の判定
        var dot = Vector2.Dot(playerAttack.transform.right, dis.normalized) * playerAttack.transform.localScale.x;
        if (dot > angle)
        {
            HitEnemy(enemy);
            yield break;
        }
        yield return new WaitForSeconds(0.1f);
        //後方の判定
        dot = Vector2.Dot(playerAttack.transform.right * -1, dis.normalized) * playerAttack.transform.localScale.x;
        if (dot > angle)
            HitEnemy(enemy);
    }

    /// <summary>
    /// 敵に攻撃が当たった
    /// </summary>
    /// <param name="enemy">対象の敵</param>
    void HitEnemy(Enemy_HP_Manager enemy)
    {
        enemy.HP -= attack;
        wl.UseWeapon(damage);
    }
}
