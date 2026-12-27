using UnityEngine;

/// <summary>
/// 装備武器が大剣の時に使用する攻撃判定
/// </summary>
public class PlayerEffect : MonoBehaviour
{
    [SerializeField] Collider coll;
    PlayerAttack playerAttack;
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
    public float DownSp => downSP;

    float timer;

    /// <summary>
    /// エフェクトのスケール
    /// </summary>
    private readonly Vector3 SET_SCALE = new Vector3(0.5f, 0.5f, 0.5f);

    private void Start()
    {
        if (magni < 0) magni = 1;
        if (damage == 0) damage = 1;
        playerAttack = transform.root.gameObject.GetComponent<PlayerAttack>();
    }

    private void OnEnable()
    {
        //表示時にプレイヤーの向きに合わせる
        if (playerAttack == null) return;
        coll.enabled = true;
        if (all)
        {
            float a = SET_SCALE.x * transform.root.localScale.x;
            transform.localScale = new Vector3(a, SET_SCALE.y, SET_SCALE.z);
        }
        if (dash)
            timer = 0;
        attack = Mathf.FloorToInt(playerAttack.atc_damage * magni);
    }

    private void Update()
    {
        if (playerAttack == null) return;
        if (dash)   //ダッシュ攻撃なら　指定時間後に消す
        {
            timer += Time.deltaTime;
            if (timer >= playerAttack.dashtime)
                coll.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))   //敵に当たった時
        {
            if (!dash)
                coll.enabled = false;
            Enemy_HP_Manager enemyHP = other.GetComponent<Enemy_HP_Manager>();

            var targetDir = other.transform.position - transform.position;
            var targetDis = targetDir.magnitude;
            var cosHalf = Mathf.Cos(angle * Mathf.Deg2Rad);

            float innerProduct1 = 0f;
            float innerProduct2 = 0f;

            //設定した当たり判定が出る方向に合わせて処理
            if (all)    //全方位が判定
                Damage(enemyHP);
            else
            {
                if (front || dash)  //前方方向 or ダッシュ攻撃なら
                    innerProduct1 = Vector2.Dot(transform.right * playerAttack.transform.localScale.x, targetDir.normalized);

                if (top)            //上方向なら
                    innerProduct2 = Vector2.Dot(transform.up, targetDir.normalized);

                //当たったか判断
                if ((innerProduct1 > cosHalf && targetDis < maxDi) || (innerProduct2 > cosHalf && targetDis < maxDi))
                    Damage(enemyHP);
            }
        }
    }

    /// <summary>
    /// 敵に攻撃が当たった
    /// </summary>
    /// <param name="enemy">対象の敵</param>
    void Damage(Enemy_HP_Manager enemyHP)
    {
        enemyHP.HP -= attack;
        wl.UseWeapon(damage);
    }
}
