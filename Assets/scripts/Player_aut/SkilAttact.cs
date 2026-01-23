using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class SkilAttact : MonoBehaviour
{
    [SerializeField, Header("必要な耐久値")] int reduceWeapon;
    [SerializeField, Header("消費耐久地")] float stopTime;
    [SerializeField, Header("チャージ時間(s)")] float chargeTime;
    [SerializeField, Header("消費SP 解")] float lightSP;
    [SerializeField, Header("消費SP 崩")] float heavySP;
    [SerializeField, Header("クールタイム")] float cTime;
    [SerializeField] GameObject effectObj;
    PlayerStatus playerData;
    WeaponLife weaponLife;
    PlayerInput playerInput;
    W_StatusDataStore data;
    W_GetStatusData getID;
    PlayerControler playerControler;
    ParticleSystem[] effect = new ParticleSystem[3];

    float timer = 0f;
    bool can;
    bool cancer = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        can = true;
        playerData = GetComponent<PlayerStatus>();
        weaponLife = GetComponent<WeaponLife>();
        data = GetComponent<W_StatusDataStore>();
        getID = GetComponent<W_GetStatusData>();
        playerControler = GetComponent<PlayerControler>();
        if (effectObj == null) effectObj = transform.GetChild(7).gameObject;
        for (int i = 0; i < 3; i++)
        {
            if (i == 0) effect[0] = effectObj.GetComponent<ParticleSystem>();
            else effect[i] = effectObj.transform.GetChild(i - 1).GetComponent<ParticleSystem>();
        }
        effectObj.SetActive(false);
        playerInput = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInput == null) return;
        if (!can) return;
        if (weaponLife.b[weaponLife.weapon]) return;
        if (playerData.condition != 1 || playerControler.hp <= 0) 
        {
            if (effectObj.activeInHierarchy)
                effectObj.SetActive(false);
            timer = 0;
            return;
        }

        bool push = playerInput.actions["skilattack"].IsPressed();
        if (playerInput.actions["Roll"].WasPressedThisFrame())
        {
            push = false;
            if (effectObj.activeInHierarchy)
                effectObj.SetActive(false);
            timer = 0;
            StartCoroutine(Cancer());
        }
        if (push && cancer) 
        {
            timer += Time.deltaTime;
            if (!effectObj.activeInHierarchy)
            {
                effectObj.SetActive(true);
                for (int i = 0; i < effect.Length; i++)
                {
                    var main = effect[i].main;
                    switch (i)
                    {
                        case 0:
                            main.startColor = Color.white; break;
                        case 1:
                            Color c = new Color(1f, 0.6784313725f, 0f, 0.09803921569f);
                            main.startColor = c; break;
                        case 2:
                            main.startColor = Color.white; break;
                    }

                }
            }
            if (timer >= chargeTime)
            {
                var main = effect[1].main;
                Color c = new Color(1f, 0f, 0f, 0.09803921569f);
                main.startColor = c;
            }
        }
        else if (timer != 0)
        {
            if (timer < chargeTime)
            {
                if (playerData.sp < lightSP)
                {
                    timer = 0;
                    return;
                }
                else
                    Light();
            }
            else
            {
                if (playerData.sp < heavySP)
                {
                    timer = 0;
                    return;
                }
                else
                    Heavy();
            }
            timer = 0;
            can = false;
            StartCoroutine(CTime());
            if (effectObj.activeInHierarchy)
                effectObj.SetActive(false);
        }
        else
            if (effectObj.activeInHierarchy)
            effectObj.SetActive(false);
    }

        void Light()
        {
            Debug.Log("スキル攻撃 解放");
            if (weaponLife.weapon == 0)
                Instantiate(data.FindWithID(getID.main).LightSkilObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
            else
                Instantiate(data.FindWithID(getID.sub).LightSkilObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
            weaponLife.nowLife[weaponLife.weapon] -= reduceWeapon;
            if (weaponLife.nowLife[weaponLife.weapon] < 0)
                weaponLife.nowLife[weaponLife.weapon] = 0;
            playerData.Prosess(lightSP);
        StartCoroutine(StopCont(1f));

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
        StartCoroutine(StopCont(2f));
    }

        IEnumerator StopCont(float v)
        {
            playerControler.enabled = false;
            yield return new WaitForSeconds(stopTime * v);
            playerControler.enabled = true;
        }

        IEnumerator CTime()
        {
        yield return new WaitForSeconds(cTime);
            can = true;
        }

    IEnumerator Cancer()
    {
        cancer = false;
        yield return new WaitForSeconds(0.3f);
        cancer = true;
    }

}
