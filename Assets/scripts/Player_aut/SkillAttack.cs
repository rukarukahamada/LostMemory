using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

/// <summary>
/// スキルを制御するクラス
/// </summary>
public class SkillAttack : MonoBehaviour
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
    WeaponDataStore data;
    GetWeaponData getID;
    PlayerController playerController;
    ParticleSystem[] effect = new ParticleSystem[3];

    float timer = 0f;
    bool can;
    bool cancel = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        can = true;
        playerData = GetComponent<PlayerStatus>();
        weaponLife = GetComponent<WeaponLife>();
        data = GetComponent<WeaponDataStore>();
        getID = GetComponent<GetWeaponData>();
        playerController = GetComponent<PlayerController>();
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
        //通常状態を維持できていなかった場合、チャージをキャンセルして、チャージ時間をリセットする
        if (playerData.condition != 1 || playerController.hp <= 0)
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

        //スキルボタンを押している、キャンセルすることができるなら チャージする
        if (push && cancel)
        {
            timer += Time.deltaTime;
            //エフェクトが出ていなければ出して、色を変える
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
            //チャージ時間が上限に達したなら、エフェクトの色を変更する
            if (timer >= chargeTime)
            {
                var main = effect[1].main;
                Color c = new Color(1f, 0f, 0f, 0.09803921569f);
                main.startColor = c;
            }
        }
        //ボタンを離した　斬撃を飛ばす
        else if (timer != 0)
        {
            //最大チャージ時間に達していない場合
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
            //チャージ時間が最大に達していた場合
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
            StartCoroutine(CTime());
            if (effectObj.activeInHierarchy)
                effectObj.SetActive(false);
        }
        //キャンセルされた
        else if (effectObj.activeInHierarchy)
            effectObj.SetActive(false);
    }

    /// <summary>
    /// クリックで発動のスキル
    /// </summary>
    void Light()
    {
        if (weaponLife.weapon == 0)
            Instantiate(data.FindWithID(getID.main).LightSkillObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
        else
            Instantiate(data.FindWithID(getID.sub).LightSkillObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
        weaponLife.nowLife[weaponLife.weapon] -= reduceWeapon;
        if (weaponLife.nowLife[weaponLife.weapon] < 0)
            weaponLife.nowLife[weaponLife.weapon] = 0;
        playerData.Process(lightSP);
        StartCoroutine(StopCount(1f));

    }

    /// <summary>
    /// 長押しで発動のスキル
    /// </summary>
    void Heavy()
    {
        if (weaponLife.weapon == 0)
            Instantiate(data.FindWithID(getID.main).HeavySkillObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
        else
            Instantiate(data.FindWithID(getID.sub).HeavySkillObj, transform.position, Quaternion.Euler(0, 90 * transform.localScale.x, 0));
        weaponLife.nowLife[weaponLife.weapon] = 0;
        playerData.Process(heavySP);
        StartCoroutine(StopCount(2f));
    }

    /// <summary>
    /// スキル発動後の動けない時間
    /// </summary>
    /// <param name="v">動けない時間の倍率</param>
    IEnumerator StopCount(float v)
    {
        playerController.enabled = false;
        yield return new WaitForSeconds(stopTime * v);
        playerController.enabled = true;
    }

    /// <summary>
    /// スキルを発動するためのクールタイム
    /// </summary>
    IEnumerator CTime()
    {
        can = false;
        yield return new WaitForSeconds(cTime);
        can = true;
    }

    /// <summary>
    /// 一定時間、スキルを発動できなくする
    /// </summary>
    IEnumerator Cancer()
    {
        cancel = false;
        yield return new WaitForSeconds(0.3f);
        cancel = true;
    }
}
