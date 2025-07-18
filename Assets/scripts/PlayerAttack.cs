using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField, Header("与えるダメージ")] public int atc_damage = 60;
    [SerializeField, Header("未割当")] float atc_delay;
    [SerializeField, Header("攻撃後の無防備時間")] float act_freeze;
    [SerializeField, Header("追撃の受付時間")] float atk_wait;
    [SerializeField, Header("回避切りの受付時間")] float ror_wait;
    [SerializeField, Header("ダッシュ攻撃の移動する速度")] float dashmove;
    [SerializeField, Header("ダッシュ攻撃の移動する時間(1/10される)")] float dashtime;

    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInput pinp;
    [SerializeField] PlayerControler playerControler;
    [SerializeField] GameObject[] effect;
    [SerializeField] GameObject smoke;

    bool firstAtt;
    bool secondAtt;
    bool endAtt;
    float timer;

    int invincibleLayer;
    int playerlayer;
    bool setror;
    float rtime;
    bool ror;

    Player_SP_Manager playerSP;

    bool falling;
    [SerializeField] Vector3 localG;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var sp = GameObject.Find("Player_SP_Manager");
        if (sp != null)
            playerSP = sp.GetComponent<Player_SP_Manager>();

        foreach (var effect in effect)
            effect.SetActive(false);
        firstAtt = false;
        secondAtt = false;
        timer = 0;

        invincibleLayer = LayerMask.NameToLayer("Invincible");
        playerlayer = LayerMask.NameToLayer("Player");
        setror = ror = falling = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 v2 = pinp.actions["Move"].ReadValue<Vector2>();
        float move = v2.x + v2.y;
        bool isAttack = pinp.actions["Attack"].WasPressedThisFrame(); //攻撃キー入力の検知

        if (gameObject.layer == invincibleLayer) //回避行動を行ったかの確認
        {
            setror= true;
        }
        if (!falling)
        {

            if (!playerControler.isGround && isAttack && !falling)
            {
                falling = true;
                rb.useGravity = false;
                rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;
                firstAtt = false;
                secondAtt = false;
                effect[0].SetActive(false);
            }
            else if (move != 0 && pinp.actions["Sprint"].IsPressed() && isAttack)
            {

                rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
                rb.useGravity = false;
                playerControler.enabled = false;

                rb.linearVelocity = new Vector3(transform.localScale.x * dashmove, 0, 0);

                StartCoroutine(DashAttack());
            }
            else if ((isAttack && !firstAtt && !endAtt) && setror && playerSP.SP >= 100)  //回避行動後、一定時間内に攻撃
            {
                ror = true;
            }
            else if (isAttack && !firstAtt && !endAtt && !ror)   //普通に攻撃
            {
                NormalAttack();
            }

            if (firstAtt) //第一段階攻撃の終了
            {
                timer += Time.deltaTime;
                if (timer > act_freeze)
                {
                    playerControler.enabled = true;
                    secondAtt = true;
                    if (timer > atk_wait)
                    {
                        effect[0].SetActive(false);
                        effect[2].SetActive(false);
                        firstAtt = false;
                        secondAtt = false;
                    }
                }
            }

            if ((secondAtt && isAttack) && !endAtt) //第二段階の攻撃
            {
                timer = 0;
                timer = 0;
                secondAtt = false;
                endAtt = true;
                playerControler.enabled = false;
                effect[0].SetActive(false);
                effect[2].SetActive(false);
                effect[1].SetActive(true);
            }

            if (endAtt) //第二段階攻撃の終了
            {
                timer += Time.deltaTime;
                if (timer > atk_wait)
                {
                    timer = 0;
                    timer = 0;
                    playerControler.enabled = true;
                    effect[1].SetActive(false);
                    firstAtt = false;
                    secondAtt = false;
                    endAtt = false;
                }
            }

            if (setror) //
            {
                rtime += Time.deltaTime;
                if (rtime > ror_wait)
                {
                    setror = false;
                    rtime = 0;
                }
            }

            if (ror && gameObject.layer == playerlayer)
            {
                playerSP.SP -= 100;
                timer = 0;
                firstAtt = true;
                playerControler.enabled = false;
                effect[2].SetActive(true);
                ror = false;
            }
        }

        if (falling ) 
        {
            if (!effect[3].activeSelf)
                effect[3].SetActive(true);
            rb.AddForce(localG, ForceMode.Acceleration);

            if (playerControler.isGround)
                StartCoroutine(DropAttack());
        }

    }

    /// <summary>
    /// 通常攻撃の一発目
    /// </summary>
    void NormalAttack()
    {
        timer = 0;
        firstAtt = true;
        playerControler.enabled = false;
        effect[0].SetActive(true);
        rb.AddForce(Vector3.right * transform.localScale.x * 3, ForceMode.Impulse);
    }


    /// <summary>
    /// 落下攻撃して着地時に実行
    /// </summary>
    /// <returns></returns>
    IEnumerator DropAttack()
    {
        playerControler.enabled = false;

        effect[3].SetActive(false);
        rb.useGravity = true;
        falling = false;

        var smokePos = transform.position;
        smokePos.x += 0.75f * transform.localScale.x;
        smokePos.y -= 0.25f;
        Instantiate(smoke, smokePos, Quaternion.identity);

        rb.constraints = RigidbodyConstraints.FreezeAll;

        yield return new WaitForSeconds(act_freeze);

        playerControler.enabled = true;
        playerControler.isGround = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    IEnumerator DashAttack()
    {
        yield return new WaitForSeconds(dashtime / 10);

        rb.useGravity = true;
    }
}
