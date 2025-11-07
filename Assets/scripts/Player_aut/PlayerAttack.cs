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
    [SerializeField, Header("ˆê‰ñ–Ú‚ÌUŒ‚‚Ì‘Oi")] public float takkuru;

    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInput pinp;
    [SerializeField] PlayerControler playerControler;
    [SerializeField] GameObject[] effect;
    [SerializeField] GameObject smoke;

    //’ÊíUŒ‚Œn
    bool firstAtt;

    //‰ñ”ğUŒ‚Œn
    int invincibleLayer;

    Player_SP_Manager playerSP;

    //—‰ºUŒ‚Œn
    bool falling;
    [SerializeField] Vector3 localG;

    private ExampleModel model;

    //Œ»İ‚Ìó‘Ô
    int condition;

    bool nowAttack;
    float timer;

    float rtime;
    bool ror;
    bool first;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var sp = GameObject.Find("Player_SP_Manager");
        if (sp != null)
            playerSP = sp.GetComponent<Player_SP_Manager>();

        foreach (var effect in effect)
            effect.SetActive(false);
        firstAtt = false;

        invincibleLayer = LayerMask.NameToLayer("Invincible");
        falling = false;

        model = new ExampleModel(gameObject);

        condition = 1;
        nowAttack = false;
        timer = 0;
        ror = false;
        first = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 v2 = pinp.actions["Move"].ReadValue<Vector2>();
        bool isAttack = pinp.actions["Attack"].WasPressedThisFrame(); //UŒ‚ƒL[“ü—Í‚ÌŒŸ’m

        if (!nowAttack && !ror) 
        {   
            //ƒ_ƒbƒVƒ…
            if (v2.x != 0 && pinp.actions["Sprint"].IsPressed()) 
                condition = 3;
            else
                condition = 1;

            //‰½–‚à‚È‚­’…’n
            if (condition == 4 && playerControler.isGround)
                condition = 1;
        }

        //—‰º
        if (!playerControler.isGround)
            condition = 4;

        if (gameObject.layer == invincibleLayer)
        {
            condition = 5;
            ror = true;
            timer = 0;
        }

        //ˆê‰ñ–Ú‚ÌUŒ‚Œãó•tŠÔ
        if (firstAtt)
        {
            timer += Time.deltaTime;
            if (timer >= atk_wait)
            {
                firstAtt = false;
                timer = 0;
                nowAttack = false;

                foreach (var attack in effect)
                    attack.SetActive(false);

                condition = 1;
            }
            if (pinp.actions["Attack"].WasPressedThisFrame())
            {
                firstAtt = false;
                timer = 0;
            }
            if (ror)
            {
                firstAtt = false;
                timer = 0;

                foreach (var attack in effect)
                    attack.SetActive(false);
            }
            if (v2.x != 0 && pinp.actions["Sprint"].IsPressed())
            {
                firstAtt = false;
                timer = 0;
                condition = 3;

                foreach (var attack in effect)
                    attack.SetActive(false);
            }
        }

        //—‰ºUŒ‚’†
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

        //‰ñ”ğŒã‚ÌUŒ‚ó•t
        if (ror)
        {
            timer += Time.deltaTime;
            condition = 5;
            if (timer >= ror_wait)
            {
                timer = 0;
                condition = 1;
                ror = false;
            }
        }

        //UŒ‚
        if (isAttack)
            switch (condition)
            {
                //UŒ‚‚³‚¹‚È‚¢
                case 0:
                    break;

                //’Êíó‘Ô
                case 1:
                    nowAttack = true;
                    condition = 0;
                    playerControler.enabled = false;
                    effect[0].SetActive(true);
                    rb.AddForce(Vector3.right * transform.localScale.x * takkuru, ForceMode.Impulse);
                    StartCoroutine(FirstAttack());
                    break;

                //“ñ‰ñ–ÚUŒ‚
                case 2:
                    condition = 0;
                    playerControler.enabled = false;
                    effect[1].SetActive(true);
                    StartCoroutine(SecondAttack());
                    break;

                //ƒ_ƒbƒVƒ…UŒ‚
                case 3:
                    nowAttack = true;
                    condition = 0;
                    playerControler.enabled = false;

                    rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
                    rb.useGravity = false;
                    rb.linearVelocity = new Vector3(transform.localScale.x * dashmove, 0, 0);

                    effect[4].SetActive(true);
                    StartCoroutine(DashAttack());
                    break;

                //—‰ºUŒ‚
                case 4:
                    nowAttack = true;
                    condition = 0;
                    playerControler.enabled = false;

                    rb.useGravity = false;
                    rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;

                    effect[0].SetActive(false);
                    effect[1].SetActive(false);
                    effect[2].SetActive(false);
                    effect[3].SetActive(true);
                    effect[4].SetActive(false);
                    falling = true;

                    break;

                //‰ñ”ğUŒ‚
                case 5:
                    nowAttack = true;
                    condition = 0;
                    playerControler.enabled = false;
                    effect[2].SetActive(true);
                    timer = 0;
                    ror = false;
                    StartCoroutine(FirstAttack());
                    //model.Decrement(100);
                    break;
            }
    }

    /// <summary>
    /// ‘æˆê’iŠK–Ú‚ÌUŒ‚Œã
    /// </summary>
    /// <returns></returns>
    IEnumerator FirstAttack()
    {
        //“ñ’iŠK–Ú‚ÌUŒ‚‚ª‰Â”\‚É‚È‚é
        yield return new WaitForSeconds(act_freeze);
        condition = 2;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
        rb.useGravity = true;

        firstAtt = true;
        playerControler.enabled = true;
    }

    /// <summary>
    /// ‘æ“ñ’iŠK–Ú‚ÌUŒ‚Œã
    /// </summary>
    /// <returns></returns>
    IEnumerator SecondAttack()
    {
        //UŒ‚I—¹A“®‚¯‚é‚æ‚¤‚É‚È‚é
        yield return new WaitForSeconds(act_freeze);
        playerControler.enabled = true;
        foreach (var attack in effect)
            attack.SetActive(false);
        nowAttack = false;
        condition = 1;
    }

    /// <summary>
    /// ƒ_ƒbƒVƒ…UŒ‚’†
    /// </summary>
    /// <returns></returns>
    IEnumerator DashAttack()
    {
        yield return new WaitForSeconds(dashtime * 0.1f);
        rb.constraints = RigidbodyConstraints.FreezeAll;

        StartCoroutine(FirstAttack());
    }

    /// <summary>
    /// —‰ºUŒ‚Œã
    /// </summary>
    /// <returns></returns>
    IEnumerator DropAttack()
    {
        yield return new WaitForSeconds(atk_wait);
        playerControler.enabled = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        condition = 1;
    }
}
/*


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

}*/
