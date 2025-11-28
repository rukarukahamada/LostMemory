using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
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
    ParticleSystem[] par = new ParticleSystem[5];
    [SerializeField] GameObject smoke;

    //’ÊíUŒ‚Œn
    bool firstAtt;

    //‰ñ”ğUŒ‚Œn
    int invincibleLayer;

    //—‰ºUŒ‚Œn
    bool falling;
    [SerializeField] Vector3 localG;

    PlayerStatus spData;

    //Œ»İ‚Ìó‘Ô
    int condition;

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

        spData = GetComponent<PlayerStatus>();

        condition = 1;
        nowAttack = false;
        timer = 0;
        ror = false;

        for (int i = 0; i < effect.Length; i++)
        {
            par[i] = effect[i].GetComponent<ParticleSystem>();
            sp[i] = effect[i].GetComponent<PlayerEffect>();
        }
    }

    public void SetColor(Color color)
    {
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
        if (isAttack && spData.sp > 0) 
        {
            nowAttack = true;
            switch (condition)
            {
                //UŒ‚‚³‚¹‚È‚¢
                case 0:
                    break;

                //’Êíó‘Ô
                case 1:
                    condition = 0;
                    effect[0].SetActive(true);
                    rb.AddForce(Vector3.right * transform.localScale.x * takkuru, ForceMode.Impulse);
                    StartCoroutine(FirstAttack());
                    spData.Prosess(sp[0].DownSp);
                    break;

                //“ñ‰ñ–ÚUŒ‚
                case 2:
                    condition = 0;
                    effect[1].SetActive(true);
                    StartCoroutine(SecondAttack());
                    spData.Prosess(sp[1].DownSp);
                    break;

                //ƒ_ƒbƒVƒ…UŒ‚
                case 3:
                    condition = 0;

                    rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
                    rb.useGravity = false;
                    rb.linearVelocity = new Vector3(transform.localScale.x * dashmove, 0, 0);

                    effect[4].SetActive(true);
                    StartCoroutine(DashAttack());
                    spData.Prosess(sp[4].DownSp);
                    break;

                //—‰ºUŒ‚
                case 4:
                    condition = 0;

                    rb.useGravity = false;
                    rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;

                    effect[0].SetActive(false);
                    effect[1].SetActive(false);
                    effect[2].SetActive(false);
                    effect[3].SetActive(true);
                    effect[4].SetActive(false);
                    falling = true;

                    spData.Prosess(sp[3].DownSp);
                    break;

                //‰ñ”ğUŒ‚
                case 5:
                    condition = 0;
                    effect[2].SetActive(true);
                    timer = 0;
                    ror = false;
                    StartCoroutine(FirstAttack());
                    spData.Prosess(sp[2].DownSp);
                    break;
            }
            playerControler.enabled = false;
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