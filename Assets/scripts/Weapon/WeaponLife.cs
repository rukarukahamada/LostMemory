using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.ComponentModel;
using System;
using Unity.VisualScripting;

public class WeaponLife : MonoBehaviour
{
    [SerializeField] PlayerStatus playerstatus;
    [SerializeField] PlayerAttack paGS;
    [SerializeField] PlayerAttackSS paSS;
    [SerializeField] WeaponLifeView wlv;
    [SerializeField] WeaponLifeViewSub wlvSub;
    [HideInInspector] public int[] weaponID = new int[2];
    [Header("武器種")] public int[] genre = new int[2];
    [Header("追加火力")] public int[] damage = new int[2];
    [Header("武器の最大耐久値")] public int[] weaponLife = new int[2];
    [Header("武器の現在耐久値")] public int[] nowLife = new int[2];
    [Header("回復する数値")] public int[] heal = new int[2];
    [Header("破損からの回復％")] public int[] raise = new int[2];
    [SerializeField, Header("回復開始までの時間")] float[] timer=new float[2];
    public Color[] color = new Color[2];
    float[] time = new float[2];

    public Sprite[] weaponImage = new Sprite[2];

    [Header("現在使用している武器")] public uint weapon = 0;
    PlayerInput playerInput;
    [SerializeField] GameObject chang;
    bool c;
    public bool[] b = new bool[2];
    float[] raisePercent = new float[2];

    restArea restArea;

    private void Start()
    {
        if (playerstatus == null) playerstatus = GetComponent<PlayerStatus>();
        if (paSS == null) paSS = GetComponent<PlayerAttackSS>();
        c = false;
        b[0] = false;
        chang.SetActive(false);
        playerInput = GetComponent<PlayerInput>();
        weapon = 0;
        if (wlvSub == null) wlvSub = transform.Find("PlayerCanvas/UIsub").gameObject.GetComponent<WeaponLifeViewSub>();
        restArea =GetComponent<restArea>();
    }

    public void GetWeapon(int i)
    {
        nowLife[i] = weaponLife[i];

        raisePercent[i] = raise[i] * 0.01f * weaponLife[i];

        if (i == 0)
        {
            wlv.WeaponLife(nowLife[0], weaponLife[0], weaponImage[0], b[0]);
            ///////////////
            SetScript(genre[0], 0);
        }
        else
            wlvSub.WeaponLife(nowLife[1], weaponLife[1],weaponImage[1], b[1]);
    }

    private void Update()
    {
        if(restArea.RestCheack)
        {
            nowLife[0] = weaponLife[0];
            nowLife[1] = weaponLife[1];
            return;
        }

        SetScript(genre[weapon], (int)weapon);
        if (playerInput.actions["Interact"].WasPressedThisFrame() && !c)  
        {
            if (weapon == 0)
            {
                weapon = 1;
                wlv.WeaponLife(nowLife[1], weaponLife[1], weaponImage[1], b[1]);
                wlvSub.WeaponLife(nowLife[0], weaponLife[0], weaponImage[0], b[0]);
            }
            else
            {
                weapon = 0;
                wlv.WeaponLife(nowLife[0], weaponLife[0], weaponImage[0], b[0]);
                wlvSub.WeaponLife(nowLife[1], weaponLife[1], weaponImage[1], b[1]);
            }
            c = true;
            chang.SetActive(true);
            StartCoroutine(ChangText());
        }

        switch (weapon)
        {
            case 0:
                Using(weapon);
                Hikagemno(1);
                break;

            case 1:
                Using(weapon);
                Hikagemno(0);
                break;
        }
    }

    void Using(uint set)
    {
        if (weaponLife[set] != nowLife[set]) //武器の現在耐久値と最大耐久値が異なるなら実行
        {
            time[set] += Time.deltaTime;
            if (time[set] > timer[0]) //設定時間ごとに   
            {
                nowLife[set] += heal[set]; //設定値分を回復
                time[set] = 0;
                if (nowLife[set] >= weaponLife[set])
                    nowLife[set] = weaponLife[set];
            }
        }

        if (nowLife[set] <= 0 && !b[set])  //武器が壊れた
        {
            nowLife[set] = 0;
            b[set] = true;
            WeaponOnOff(genre[set], false);
        }

        if (b[set] && nowLife[set] >= raisePercent[set])  //武器が修復された
        {
            WeaponOnOff(genre[set], true);
            b[set] = false;
        }
        else if(b[set])
            WeaponOnOff(genre[set], false);

        wlv.WeaponLife(nowLife[set], weaponLife[set], weaponImage[set], b[set]);
    }

    void Hikagemno(int set)
    {
        if (weaponLife[set] != nowLife[set]) //武器の現在耐久値と最大耐久値が異なるなら実行
        {
            time[set] += Time.deltaTime;
            if (time[set] >= timer[1])  //設定時間ごとに   
            {
                nowLife[set] += heal[set]; //設定値分を回復
                time[set] = 0;
                if (nowLife[set] >= weaponLife[set])
                    nowLife[set] = weaponLife[set];
                wlvSub.WeaponLife(nowLife[set], weaponLife[set], weaponImage[set], b[set]);
            }
        }
        if (b[set] && nowLife[set] >= raisePercent[set]) //武器が修復された
        {
            b[set] = false;
            wlvSub.WeaponLife(nowLife[set], weaponLife[set], weaponImage[set], b[set]);
        }
    }

    public void UseWeapon(int damage) //攻撃が当たるタイミングで実行
    {
        nowLife[weapon] -= damage;
        time[weapon] = 0;
        wlv.WeaponLife(nowLife[weapon], weaponLife[weapon], weaponImage[weapon], b[weapon]);
    }

    IEnumerator ChangText()
    {
        yield return new WaitForSeconds(0.5f);
        chang.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        c = false;
    }
   
    public void SetScript(int genre, int ms)
    {
        paGS.enabled = (genre == (int)W_StatusData.WeaponGenre.大剣);
        paSS.enabled = (genre == (int)W_StatusData.WeaponGenre.直剣);

        switch (genre) //武器種ごとに実行するコードを変える
        {
            case 0:
                paGS.atc_damage = playerstatus.damage + damage[ms];
                paGS.SetColor(color[ms]);
                break;

            case 1:
                paSS.atc_damage = playerstatus.damage + damage[ms];
                paSS.SetColor(color[ms]);
                break;
        }
        if(paGS.enabled&&paSS.enabled)
            Debug.LogError("このテキストが出るのはおかしいよ");
    }

    void WeaponOnOff(int genre,bool onoff)
    {
        switch (genre)
        {
            case 0: paGS.enabled = onoff; break;
            case 1: paSS.enabled = onoff; break;
        }
    }
}
