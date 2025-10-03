using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static Player_SP_Manager;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField, Header("‰Šúƒ_ƒ")] public int damage = 60;
    [SerializeField, Header("+•Ší‰Î—Í")] public int atc_damage;
    [SerializeField, Header("UŒ‚Œã‚Ì–³–h”õŠÔ")] float act_freeze;
    [SerializeField, Header("’ÇŒ‚‚Ìó•tŠÔ")] float atk_wait;
    [SerializeField, Header("‰ñ”ğØ‚è‚Ìó•tŠÔ")] float ror_wait;
    [SerializeField, Header("ƒ_ƒbƒVƒ…UŒ‚‚ÌˆÚ“®‚·‚é‘¬“x")] float dashmove;
    [SerializeField, Header("ƒ_ƒbƒVƒ…UŒ‚‚ÌˆÚ“®‚·‚éŠÔ(1/10‚³‚ê‚é)")] public float dashtime;

    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInput pinp;
    [SerializeField] PlayerControler playerControler;
    [SerializeField] GameObject[] effect;
    [SerializeField] GameObject smoke;

    //’ÊíUŒ‚Œn
    bool firstAtt;
    bool secondAtt;
    bool endAtt;
    float timer;

    //‰ñ”ğUŒ‚Œn
    int invincibleLayer;
    int playerlayer;
    bool setror;
    float rtime;
    bool ror;

    Player_SP_Manager playerSP;

    //—‰ºUŒ‚Œn
    bool falling;
    [SerializeField] Vector3 localG;

    //ƒ_ƒbƒVƒ…UŒ‚Œn
    bool dashAtt;

    private ExampleModel model;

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

        dashAtt = false;

        model = new ExampleModel(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 v2 = pinp.actions["Move"].ReadValue<Vector2>();
        float move = v2.x + v2.y;
        bool isAttack = pinp.actions["Attack"].WasPressedThisFrame(); //UŒ‚ƒL[“ü—Í‚ÌŒŸ’m

        if (gameObject.layer == invincibleLayer) //‰ñ”ğs“®‚ğs‚Á‚½‚©‚ÌŠm”F
        {
            setror = true;
        }
        if (!falling) //—‰ºUŒ‚‚ğs‚Á‚Ä‚¢‚È‚¢
        {

            if (!playerControler.isGround && isAttack && !falling) //—‰ºUŒ‚‚ğs‚¤
            {
                falling = true;
                rb.useGravity = false;
                rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;
                firstAtt = false;
                secondAtt = false;
                effect[0].SetActive(false);
            }
            else if (move != 0 && pinp.actions["Sprint"].IsPressed() && isAttack && !dashAtt && !endAtt)   //ƒ_ƒbƒVƒ…UŒ‚‚ğs‚¤
            {
                dashAtt = true;
                rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
                rb.useGravity = false;
                playerControler.enabled = false;

                rb.linearVelocity = new Vector3(transform.localScale.x * dashmove, 0, 0);

                effect[4].SetActive(true);
                StartCoroutine(DashAttack());
            }
            else if ((isAttack && !firstAtt && !endAtt) && setror && model.Num >= 100)  //‰ñ”ğs“®ŒãAˆê’èŠÔ“à‚ÉUŒ‚
            {
                ror = true;
            }
            else if (isAttack && !firstAtt && !endAtt && !ror && playerControler.enabled) //•’Ê‚ÉUŒ‚
            {
                NormalAttack();
            }

            if (firstAtt) //‘æˆê’iŠKUŒ‚‚ÌI—¹
            {
                timer += Time.deltaTime;
                if (timer > act_freeze)
                {
                    rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
                    playerControler.enabled = true;
                    secondAtt = true;
                    rb.useGravity = true;
                    if (timer > atk_wait)
                    {
                        effect[0].SetActive(false);
                        effect[2].SetActive(false);
                        effect[4].SetActive(false);
                        firstAtt = false;
                        secondAtt = false;
                        dashAtt = false;
                    }
                }
            }

            if ((secondAtt && isAttack) && !endAtt) //‘æ“ñ’iŠK‚ÌUŒ‚
            {
                timer = 0;
                playerControler.enabled = false;
                secondAtt = false;
                endAtt = true;
                effect[0].SetActive(false);
                effect[2].SetActive(false);
                effect[4].SetActive(false);
                effect[1].SetActive(true);
            }

            if (endAtt) //‘æ“ñ’iŠKUŒ‚‚ÌI—¹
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
                    dashAtt = false;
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
                model.Decrement(100);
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

                StartCoroutine(DropAttack());
            }
        }

    }

    /// <summary>
    /// ’ÊíUŒ‚‚Ìˆê”­–Ú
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
    /// —‰ºUŒ‚‚µ‚Ä’…’n‚ÉÀs
    /// </summary>
    /// <returns>act_freeze•bŒã‚É“®‚¯‚é‚æ‚¤‚É‚È‚é</returns>
    IEnumerator DropAttack()
    {
        yield return new WaitForSeconds(act_freeze);

        playerControler.enabled = true;
        playerControler.isGround = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }
    /// <summary>
    /// ƒ_ƒbƒVƒ…UŒ‚‚ğs‚Á‚½
    /// </summary>
    /// <returns></returns>
    IEnumerator DashAttack()
    {
        yield return new WaitForSeconds(dashtime / 10);

        rb.constraints = RigidbodyConstraints.FreezeAll;
        playerControler.enabled = false;
        timer = 0;
        firstAtt = true;        
    }

}
