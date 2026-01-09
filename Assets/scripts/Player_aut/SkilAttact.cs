using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class SkilAttact : MonoBehaviour
{
    [SerializeField,Header("必要な耐久値")] int reduceWeapon;
    [SerializeField,Header("消費耐久地") ] float stopTime;
    [SerializeField,Header("消費SP 解") ] float lightSP;
    [SerializeField,Header("消費SP 崩") ] float heavySP;
    [SerializeField,Header("クールタイム") ] float cTime;
    PlayerStatus playerData;
    WeaponLife weaponLife;
    PlayerInput playerInput;
    W_StatusDataStore data;
    W_GetStatusData getID;
    PlayerControler playerControler;    

    float timer = 0f;
    bool can;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        can = true;
        playerData = GetComponent<PlayerStatus>();
        weaponLife = GetComponent<WeaponLife>();
        data = GetComponent<W_StatusDataStore>();
        getID = GetComponent<W_GetStatusData>();
        playerControler = GetComponent<PlayerControler>();
        playerInput = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    { 
        if (playerInput == null) return;
        if (!can) return;
        if(weaponLife.nowLife[weaponLife.weapon] <= 0) return;
        if (playerData.condition != 1)
        {
            timer = 0;
            return;
        }

        bool push = playerInput.actions["skilattack"].IsPressed();
        if(playerInput.actions["Roll"].WasPressedThisFrame())
        {
            push = false;
            timer = 0;
        }
        if (push)
            timer += Time.deltaTime;
        else if (timer != 0)
        {
            if (timer < 0.25f)
                if (playerData.sp < lightSP) 
                {
                    timer = 0;
                    return;
                }
                else
                    Light();
            else
                if(playerData.sp < heavySP)
            {
                timer = 0;
                return;
            }
            else
                Heavy();
            timer = 0;
            can = false;
            StartCoroutine(StopCont());
            StartCoroutine(CTime());
        }
    }

    void Light()
    {
        Debug.Log("スキル攻撃 解放");
        if (weaponLife.weapon == 0)
            Instantiate(data.FindWithID(getID.main).LightSkilObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
        else
            Instantiate(data.FindWithID(getID.sub).LightSkilObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
        weaponLife.nowLife[weaponLife.weapon] -= reduceWeapon;
        if(weaponLife.nowLife[weaponLife.weapon] < 0)
            weaponLife.nowLife[weaponLife.weapon] = 0;
        playerData.Prosess(lightSP);

    }

    void Heavy()
    {
        Debug.Log("スキル攻撃 崩壊");

        if (weaponLife.weapon == 0)
            Instantiate(data.FindWithID(getID.main).HeavySkilObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
        else
            Instantiate(data.FindWithID(getID.sub).HeavySkilObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
        weaponLife.nowLife[weaponLife.weapon] = 0;
        playerData.Prosess(heavySP);
    }

    IEnumerator StopCont()
    {
        playerControler.enabled = false;
        yield return new WaitForSeconds(stopTime);
        playerControler.enabled = true;
    }

    IEnumerator CTime()
    {
        yield return new WaitForSeconds(cTime);
        can = true;
    }
}