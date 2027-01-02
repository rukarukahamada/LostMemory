using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 武器種「大剣」の時の挙動のクラス
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    [SerializeField, Header("+武器火力")] public int atc_damage;
    [SerializeField, Header("攻撃後の無防備時間")] float act_freeze;
    [SerializeField, Header("追撃の受付時間")] float atk_wait;
    [SerializeField, Header("回避切りの受付時間")] float ror_wait;
    [SerializeField, Header("ダッシュ攻撃の移動する速度")] float dashmove;
    [SerializeField, Header("ダッシュ攻撃の移動する時間(1/10される)")] public float dashtime;
    [SerializeField, Header("一回目の攻撃時の前進")] public float takkuru;

    [SerializeField] Animator animator; // アニメーション

    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInput pinp;
    [SerializeField] PlayerController playerControler;
    [SerializeField] GameObject[] effect;
    ParticleSystem[] par = new ParticleSystem[5];
    [SerializeField] GameObject smoke;

    //通常攻撃系
    bool firstAtt;

    //回避攻撃系
    int invincibleLayer;

    //落下攻撃系
    bool falling;
    [SerializeField] Vector3 localG;

    PlayerStatus playerData;

    bool nowAttack;
    float timer;

    bool ror;
    PlayerEffect[] sp = new PlayerEffect[5];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var effect in effect)
            effect.SetActive(false);
        firstAtt = false;

        invincibleLayer = LayerMask.NameToLayer("Invincible");
        falling = false;

        playerData = GetComponent<PlayerStatus>();

        playerData.condition = 1;
        nowAttack = false;
        timer = 0;
        ror = false;
    }

    /// <summary>
    /// 使用している武器に応じて、エフェクトの色を変える
    /// </summary>
    /// <param name="color">変更後の色</param>
    public void SetColor(Color color)
    {
        if(par[0] == null)
        {
            for (int i = 0; i < effect.Length; i++)
            {
                par[i] = effect[i].GetComponent<ParticleSystem>();
                sp[i] = effect[i].GetComponent<PlayerEffect>();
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

        //攻撃や回避をしていない時
        if (!nowAttack && !ror)
        {
            //ダッシュ
            if (v2.x != 0 && pinp.actions["Sprint"].IsPressed())
                playerData.condition = 3;
            else
                playerData.condition = 1;

            //何事もなく着地
            if (playerData.condition == 4 && playerControler.isGround)
                playerData.condition = 1;
        }

        //落下・着地
        if (!playerControler.isGround)
            playerData.condition = 4;
        else if (playerData.condition == 4 && playerControler.isGround)
            playerData.condition = 1;

        //回避しているなら
        if (gameObject.layer == invincibleLayer)
        {
            playerData.condition = 5;
            ror = true;
            timer = 0;
        }

        //一回目の攻撃後受付時間
        if (firstAtt)
        {
            timer += Time.deltaTime;
            //受付時間を超過した
            if (timer >= atk_wait)  
            {
                //状況をリセット
                firstAtt = false;
                timer = 0;
                nowAttack = false;

                foreach (var attack in effect)
                    attack.SetActive(false);

                playerData.condition = 1;
            }
            //攻撃をした
            if (pinp.actions["Attack"].WasPressedThisFrame())   
            {
                firstAtt = false;
                timer = 0;
            }
            //回避をした
            if (ror)    
            {
                firstAtt = false;
                timer = 0;

                foreach (var attack in effect)
                    attack.SetActive(false);
            }
            //ダッシュをした
            if (v2.x != 0 && pinp.actions["Sprint"].IsPressed())    
            {
                firstAtt = false;
                timer = 0;
                playerData.condition = 3;

                foreach (var attack in effect)
                    attack.SetActive(false);
            }
        }

        //落下攻撃中
        if (falling)
        {
            rb.AddForce(localG, ForceMode.Acceleration);

            if (playerControler.isGround)
            {
                effect[3].SetActive(false);
                rb.useGravity = true;
                falling = false;

                var smokePos = transform.position;
                smokePos.x += 0.75f * transform.localScale.x;
                smokePos.y -= 0.25f;
                Instantiate(smoke, smokePos, Quaternion.identity);

                rb.constraints = RigidbodyConstraints.FreezeAll;

                StartCoroutine(DropAttack());
            }
        }

        //回避後の攻撃受付
        if (ror)
        {
            timer += Time.deltaTime;
            playerData.condition = 5;
            if (timer >= ror_wait)
            {
                timer = 0;
                playerData.condition = 1;
                ror = false;
            }
        }

        //攻撃
        if (isAttack && playerData.sp > 0)
        {
            nowAttack = true;
            switch (playerData.condition)
            {
                //攻撃させない
                case 0:
                    break;

                //通常状態
                case 1:

                    playerData.condition = 0;

                    animator.ResetTrigger("Attack_2");
                    animator.SetTrigger("Attack_1");

                    effect[0].SetActive(true);
                    rb.AddForce(Vector3.right * transform.localScale.x * takkuru, ForceMode.Impulse);
                    StartCoroutine(FirstAttack());
                    playerData.Process(sp[0].DownSp);
                    break;


                //二回目攻撃
                case 2:
                    playerData.condition = 0;

                    animator.ResetTrigger("Attack_2");
                    animator.SetTrigger("Attack_1");

                    effect[1].SetActive(true);
                    StartCoroutine(SecondAttack());
                    playerData.Process(sp[1].DownSp);
                    break;

                //ダッシュ攻撃
                case 3:
                    playerData.condition = 0;

                    rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
                    rb.useGravity = false;
                    rb.linearVelocity = new Vector3(transform.localScale.x * dashmove, 0, 0);

                    effect[4].SetActive(true);
                    StartCoroutine(DashAttack());
                    playerData.Process(sp[4].DownSp);
                    break;

                //落下攻撃
                case 4:
                    playerData.condition = 0;

                    rb.useGravity = false;
                    rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;

                    effect[0].SetActive(false);
                    effect[1].SetActive(false);
                    effect[2].SetActive(false);
                    effect[3].SetActive(true);
                    effect[4].SetActive(false);
                    falling = true;

                    playerData.Process(sp[3].DownSp);
                    break;

                //回避攻撃
                case 5:
                    playerData.condition = 0;
                    effect[2].SetActive(true);
                    timer = 0;
                    ror = false;
                    StartCoroutine(FirstAttack());
                    playerData.Process(sp[2].DownSp);
                    break;
            }
            playerControler.enabled = false;
        }
    }

    /// <summary>
    /// 第一段階目の攻撃後
    /// </summary>
    /// <returns></returns>
    IEnumerator FirstAttack()
    {
        //二段階目の攻撃が可能になる
        yield return new WaitForSeconds(act_freeze);
        playerData.condition = 2;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
        rb.useGravity = true;

        firstAtt = true;
        playerControler.enabled = true;
    }

    /// <summary>
    /// 第二段階目の攻撃後
    /// </summary>
    IEnumerator SecondAttack()
    {
        //攻撃終了、動けるようになる
        yield return new WaitForSeconds(act_freeze);
        playerControler.enabled = true;
        foreach (var attack in effect)
            attack.SetActive(false);
        nowAttack = false;
        playerData.condition = 1;
    }

    /// <summary>
    /// ダッシュ攻撃中
    /// </summary>
    IEnumerator DashAttack()
    {
        yield return new WaitForSeconds(dashtime * 0.1f);
        rb.constraints = RigidbodyConstraints.FreezeAll;

        StartCoroutine(FirstAttack());
    }

    /// <summary>
    /// 落下攻撃後
    /// </summary>
    IEnumerator DropAttack()
    {
        yield return new WaitForSeconds(atk_wait);
        playerControler.enabled = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        playerData.condition = 1;
    }
}