using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField, Header("—^‚¦‚éƒ_ƒ[ƒW")] int atc_damage;
    [SerializeField, Header("–¢Š„“–")] float atc_delay;
    [SerializeField, Header("UŒ‚Œã‚Ì–³–h”õŽžŠÔ")] float act_freeze;
    [SerializeField, Header("’ÇŒ‚‚ÌŽó•tŽžŠÔ")] float atk_wait;

    [HideInInspector] public int enemyHP;

    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInput pinp;
    [SerializeField] PlayerControler playerControler;
    [SerializeField] GameObject[] effect;

    bool firstAtt;
    bool secondAtt;
    bool endAtt;
    float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var effect in effect)
            effect.SetActive(false);
        firstAtt = false;
        secondAtt = false;
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        bool isAttack = pinp.actions["Attack"].WasPressedThisFrame();

        if ((isAttack && !firstAtt) && !endAtt)
        {
            timer = 0;
            firstAtt = true;
            playerControler.enabled = false;
            effect[0].SetActive(true);
            rb.AddForce(Vector3.right * transform.localScale.x * 3, ForceMode.Impulse);
        }

        if (firstAtt)
        {
            timer += Time.deltaTime;
            if (timer > act_freeze)
            {
                playerControler.enabled = true;
                secondAtt = true;
                if (timer > atk_wait)
                {
                    effect[0].SetActive(false);
                    firstAtt = false;
                    secondAtt = false;
                }
            }
        }

        if ((secondAtt && isAttack) && !endAtt)
        {
            timer = 0;
            timer = 0;
            secondAtt = false;
            endAtt = true;
            playerControler.enabled = false;
            effect[0].SetActive(false);
            effect[1].SetActive(true);
            endAtt = true;
        }

        if (endAtt)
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
    }

    public void Damage()
    {

    }
}
