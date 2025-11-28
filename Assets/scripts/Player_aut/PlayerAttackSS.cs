using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttackSS : MonoBehaviour
{
    [SerializeField, Header("+武器火力")] public int atc_damage;
    [SerializeField, Header("攻撃後の無防備時間")] float act_freeze;
    [SerializeField, Header("追撃の受付時間")] float atk_wait;
    [SerializeField, Header("回避切りの受付時間")] float ror_wait;
    [SerializeField, Header("ダッシュ攻撃の移動する速度")] float dashmove;
    [SerializeField, Header("ダッシュ攻撃の移動する時間(1/10される)")] public float dashtime;
    [SerializeField, Header("一回目の攻撃時の前進")] float takkuru;

    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInput pinp;
    [SerializeField] PlayerControler playerControler;
    [SerializeField] GameObject[] effect;
    ParticleSystem[] par = new ParticleSystem[5];

    int condition;
    bool changCon = false;
    PlayerStatus spData;
    
    int attackCount;
    float countReset;

    int invincibleLayer;

    bool air = false;
    float wait;

    bool rot;
    float rot_time;
    bool eva = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (pinp == null) pinp = GetComponent<PlayerInput>();
        if (playerControler == null) playerControler = GetComponent<PlayerControler>();
        invincibleLayer = LayerMask.NameToLayer("Invincible");
        spData = GetComponent<PlayerStatus>();
        condition = 1;
        attackCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (!enabled) return;
        Vector2 v2 = pinp.actions["Move"].ReadValue<Vector2>();
        bool isAttack = pinp.actions["Attack"].WasPressedThisFrame(); //攻撃キー入力の検知

        if (!changCon)
        {
            if (!playerControler.isGround) condition = 4;   //空中
            else if (v2.x != 0 && pinp.actions["Sprint"].IsPressed()) condition = 3; //ダッシュ
            else if (gameObject.layer == invincibleLayer) { rot = true; rot_time = 0; }
            else if (attackCount >= 3) condition = 2;
            else condition = 1;
        }
        if (rot)
        {
            rot_time += Time.deltaTime;
            if (rot_time >= ror_wait)
            {
                rot_time = 0;
                rot = false;
            }
            else condition = 5;
        }

        if (isAttack && spData.sp > 0)
        {
            playerControler.enabled = false;
            switch (condition)
            {
                case 0://攻撃させない
                    break;

                case 1://一回目 + 二回目 + 三回目 
                    StartCoroutine(NormalAttack());
                    break;

                case 2://finish 
                    StartCoroutine(FinishAttack());
                    break;

                case 3://ダッシュ 
                    StartCoroutine(DashAttack());
                    break;

                case 4://空中攻撃 
                    StartCoroutine(AirAttack());
                    break;

                case 5://回避切り 
                    StartCoroutine(Evasion());
                    break;
            }
        }

        if (attackCount > 0) AttackCountReSetter();
        if (air) Air();
        if (eva) EvaAttack();
    }

    /// <summary>
    /// 通常攻撃 1 2 3 の実行
    /// </summary>
    IEnumerator NormalAttack()
    {
        condition = 0;
        changCon = true;
        countReset = 0;
        attackCount++;
        rb.AddForce(Vector3.right * transform.localScale.x * takkuru, ForceMode.Impulse);
        /*攻撃エフェクトを出す
        if(attackCount==2) 二回目の斬撃
        else 一回目と三回目の斬撃*/
        yield return new WaitForSeconds(act_freeze);
        changCon = false;
        playerControler.enabled = true;
        /* すべて非表示
        foreach(GameObject sl in effect)
            sl.SetActive(false);*/
    }

    /// <summary>
    /// 最後の攻撃
    /// </summary>
    IEnumerator FinishAttack()
    {
        condition = 0;
        changCon = true;
        countReset = 0;
        attackCount = 0;
        rb.AddForce(Vector3.right * transform.localScale.x * takkuru, ForceMode.Impulse);
        /*エフェクトを出す
        effect[n].SetActive(true);*/
        yield return new WaitForSeconds(act_freeze);
        changCon = false;
        playerControler.enabled = true;
        //effect[n].SetActive(false);
    }

    void AttackCountReSetter()
    {
        countReset += Time.deltaTime;
        if (countReset >= atk_wait)
        {
            attackCount = 0;
            countReset = 0;
        }
    }

    /// <summary>
    /// ダッシュ攻撃
    /// </summary>
    /// <returns></returns>
    IEnumerator DashAttack()
    {
        condition = 0;
        countReset = 0;
        attackCount++;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.useGravity = false;
        rb.linearVelocity = new Vector3(transform.localScale.x * dashmove, 0, 0);
        //プレイヤーに当たり判定をつける  レイヤーをいじるのか否か 判定かコライダーか

        yield return new WaitForSeconds(dashtime * 0.1f);
        //プレイヤーの当たり判定を消す
        //effect[n].SetActive(true);
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        yield return new WaitForSeconds(act_freeze);
        playerControler.enabled = true;
        //effect[n].SetActive(False);
    }

    /// <summary>
    /// 空中攻撃
    /// </summary>
    IEnumerator AirAttack()
    {
        condition = 0;
        countReset = 0;
        attackCount++;
        air = true;
        wait = 0;
        //effect[n].SetActive(true);
        yield return null;
    }
    void Air()
    {
        wait += Time.deltaTime;
        if (wait >= act_freeze) playerControler.enabled = true;
        if(wait >= atk_wait)
        {
            air = false;
            //effect[n].SetActive(false);
            wait = 0;
        }
        if (playerControler.isGround)
        {
            air = false;
            //effect[n].SetActive(false);
            wait = 0;
        }
    }

    /// <summary>
    /// 回転切り
    /// </summary>
    IEnumerator Evasion()
    {
        condition = 0;
        rot_time = 0;
        rot = false;
        countReset = 0;
        attackCount++;
        eva = true;
        wait = 0;
        //effect[n].SetActive(true);
        yield return null;
    }
    void EvaAttack()
    {
        wait += Time.deltaTime;

    }
}
