using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField, Header("—^‚¦‚éƒ_ƒ[ƒW")] public int atc_damage = 60;
    [SerializeField, Header("–¢Š„“–")] float atc_delay;
    [SerializeField, Header("UŒ‚Œã‚Ì–³–h”õŠÔ")] float act_freeze;
    [SerializeField, Header("’ÇŒ‚‚Ìó•tŠÔ")] float atk_wait;
    [SerializeField, Header("‰ñ”ğØ‚è‚Ìó•tŠÔ")] float ror_wait;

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
        bool isAttack = pinp.actions["Attack"].WasPressedThisFrame(); //UŒ‚ƒL[“ü—Í‚ÌŒŸ’m

        if (gameObject.layer == invincibleLayer) //‰ñ”ğs“®‚ğs‚Á‚½‚©‚ÌŠm”F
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
            if ((isAttack && !firstAtt && !endAtt) && setror && playerSP.SP >= 100)  //‰ñ”ğs“®ŒãAˆê’èŠÔ“à‚ÉUŒ‚
            {
                ror = true;
            }
            else if (isAttack && !firstAtt && !endAtt && !ror && playerControler.isGround)  //•’Ê‚ÉUŒ‚
            {
                NormalAttack();
            }

            if (firstAtt) //‘æˆê’iŠKUŒ‚‚ÌI—¹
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

            if ((secondAtt && isAttack) && !endAtt) //‘æ“ñ’iŠK‚ÌUŒ‚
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

}
