using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 武器種「直剣」の時の挙動のクラス
/// </summary>
public class PlayerAttackSS : MonoBehaviour
{
    [SerializeField, Header("+武器火力")] public int atc_damage;
    [SerializeField, Header("攻撃後の無防備時間")] float act_freeze;
    [SerializeField, Header("追撃の受付時間")] float atk_wait;
    [SerializeField, Header("回避切りの受付時間")] float ror_wait;
    [SerializeField, Header("ダッシュ攻撃の移動する速度")] float dashmove;
    [SerializeField, Header("ダッシュ攻撃の移動する時間(1/10される)")] public float dashtime;
    [SerializeField, Header("空中の受付拒否時間(1/10される)")] public float airtime;
    [SerializeField, Header("一回目の攻撃時の前進")] float takkuru;

    [SerializeField] Animator animator; // アニメーション

    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInput pinp;
    [SerializeField] PlayerController playerControler;
    [SerializeField] GameObject[] effect;
    ParticleSystem[] par = new ParticleSystem[8];

    PlayerEffect_SS[] sp = new PlayerEffect_SS[7];

    bool changCon = false;
    PlayerStatus playerData;
    
    int attackCount;
    float countReset;

    int invincibleLayer;

    bool air = false;
    float wait;

    bool rot;
    float rot_time;

    bool isAir = false;
    bool eva;

    private void Awake()
    {
        foreach (var effect in effect)
            effect.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (pinp == null) pinp = GetComponent<PlayerInput>();
        if (playerControler == null) playerControler = GetComponent<PlayerController>();
        invincibleLayer = LayerMask.NameToLayer("Invincible");
        playerData = GetComponent<PlayerStatus>();
        playerData.condition = 1;
        attackCount = 0;
    }

    /// <summary>
    /// 使用している武器に応じて、エフェクトの色を変える
    /// </summary>
    /// <param name="color">変更後の色</param>
    public void SetColor(Color color)
    {
        int no = 0;
        if (par[0] == null) 
        {
            for (int i = 0; i < effect.Length; i++)
            {
                int childCount = effect[i].transform.childCount;
                for (int j = 0; j < childCount; j++) 
                {
                    par[no] = effect[i].transform.GetChild(j).GetComponent<ParticleSystem>();
                    no++;
                }
                sp[i] = effect[i].GetComponent<PlayerEffect_SS>();
            }
        }
        foreach (var effect in par)
        {
            var main = effect.main;
            main.startColor = new ParticleSystem.MinMaxGradient(color);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!enabled) return;
        Vector2 v2 = pinp.actions["Move"].ReadValue<Vector2>();
        bool isAttack = pinp.actions["Attack"].WasPressedThisFrame(); //攻撃キー入力の検知

        if (!changCon)
        {
            if (!playerControler.isGround) playerData.condition = 4;   //空中
            else if (v2.x != 0 && pinp.actions["Sprint"].IsPressed()) playerData.condition = 3; //ダッシュ
            else if (gameObject.layer == invincibleLayer) { rot = true; rot_time = 0; }
            else if (attackCount >= 3) playerData.condition = 2;
            else playerData.condition = 1;
        }
        if (rot)
        {
            rot_time += Time.deltaTime;
            if (rot_time >= ror_wait)
            {
                rot_time = 0;
                rot = false;
            }
            else playerData.condition = 5;
        }

        if (isAttack && playerData.sp > 0 && !isAir && !eva)
        {
            playerControler.enabled = false;
            switch (playerData.condition)
            {
                case 0://攻撃させない
                    break;

                case 1://一回目 + 二回目 + 三回目 
                    animator.ResetTrigger("Attack_2");
                    animator.SetTrigger("Attack_1");
                    StartCoroutine(NormalAttack());
                    break;

                case 2://finish 
                    animator.ResetTrigger("Attack_2");
                    animator.SetTrigger("Attack_1");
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
        playerData.condition = 0;
        changCon = true;
        countReset = 0;
        attackCount++;
        rb.AddForce(Vector3.right * transform.localScale.x * takkuru, ForceMode.Impulse);
        if (attackCount == 2)
        {
            effect[1].SetActive(true);
            playerData.Process(sp[1].DownSp);
        }
        else
        {
            effect[0].SetActive(true);
            playerData.Process(sp[0].DownSp);
        }
        yield return new WaitForSeconds(act_freeze);
        changCon = false;
        playerControler.enabled = true;
        effect[0].SetActive(false);
        effect[1].SetActive(false);
    }

    /// <summary>
    /// 最後の攻撃
    /// </summary>
    IEnumerator FinishAttack()
    {
        playerData.Process(sp[2].DownSp);
        playerData.condition = 0;
        changCon = true;
        countReset = 0;
        attackCount = 0;
        rb.AddForce(Vector3.right * transform.localScale.x * takkuru, ForceMode.Impulse);
        effect[2].SetActive(true);
        yield return new WaitForSeconds(act_freeze * 1.12f);
        changCon = false;
        playerControler.enabled = true;
        effect[2].SetActive(false);
    }

    /// <summary>
    /// 攻撃回数のリセッター
    /// </summary>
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
    /// ダッシュ攻撃  一定時間その場にとどまる
    /// </summary>
    IEnumerator DashAttack()
    {
        playerData.Process(sp[4].DownSp);
        playerData.condition = 0;
        countReset = 0;
        attackCount++;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.useGravity = false;
        rb.linearVelocity = new Vector3(transform.localScale.x * dashmove, 0, 0);
        effect[3].SetActive(true);

        yield return new WaitForSeconds(dashtime * 0.1f);
        effect[3].SetActive(false);
        effect[4].SetActive(true);
        rb.constraints = RigidbodyConstraints.FreezeAll;

        yield return new WaitForSeconds(act_freeze * 1.3f);
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
        rb.useGravity = true;
        playerControler.enabled = true;
        effect[4].SetActive(false);
    }

    /// <summary>
    /// 空中攻撃
    /// </summary>
    IEnumerator AirAttack()
    {
        playerData.Process(sp[5].DownSp);
        playerData.condition = 0;
        countReset = 0;
        attackCount++;
        air = true;
        wait = 0;
        effect[5].SetActive(true);
        isAir = true; 
        yield return null;
    }
    /// <summary>
    /// 空中攻撃時のクールタイム
    /// </summary>
    void Air()
    {
        wait += Time.deltaTime;
        //空中攻撃が終了
        if (wait >= airtime * 0.1f) 
        {
            playerControler.enabled = true;
            air = false;
            effect[5].SetActive(false);
            wait = 0;
            isAir = false;
        }
        //着地して終了
        if (playerControler.isGround)
        {
            air = false;
            effect[5].SetActive(false);
            wait = 0; 
            playerControler.enabled = true;
            isAir = false;
        }
    }

    /// <summary>
    /// 回転切り
    /// </summary>
    IEnumerator Evasion()
    {
        playerData.Process(sp[6].DownSp);
        playerData.condition = 0;
        rot_time = 0;
        rot = false;
        countReset = 0;
        attackCount++;
        effect[6].SetActive(true);
        wait = 0;
        eva = true;
        playerControler.enabled = false;
        yield return null;
    }
    /// <summary>
    /// 回避切りのクールタイム
    /// </summary>
    void EvaAttack()
    {
        wait += Time.deltaTime;
        if (wait >= act_freeze)
        {
            playerControler.enabled = true;
            effect[6].SetActive(false);
            wait = 0;
            eva = false;
        }
    }
}
