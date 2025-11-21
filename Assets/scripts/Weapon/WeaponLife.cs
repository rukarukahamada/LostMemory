using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class WeaponLife : MonoBehaviour
{ 
    [SerializeField] PlayerControler pc;
    [SerializeField] PlayerAttack pa;
    [SerializeField] WeaponLifeView wlv;
    [SerializeField] WeaponLifeViewSub wlvSub;
    [SerializeField,Header("追加火力")]public int[] damage = new int[2];
    [SerializeField, Header("武器の最大耐久値")] public int[] weaponLife = new int[2];
    [SerializeField, Header("武器の現在耐久値")] public int[] nowLife = new int[2];
    [SerializeField, Header("回復する数値")] public int[] heal = new int[2];
    [SerializeField, Header("破損からの回復％")] public int[] raise = new int[2];
    [SerializeField, Header("回復開始までの時間")] float[] timer=new float[2];
    public Color[] color = new Color[2];
    public ParticleSystem[] par=new ParticleSystem[5];
    float[] time = new float[2];

    [Header("現在使用している武器")] public int weapon = 0;
    PlayerInput playerInput;
    [SerializeField] GameObject chang;
    bool c;
    bool[] b = new bool[2];
    int[] raisePercent = new int[2];

    private void Start()
    {
        c = false;
        b[0] = false;
        chang.SetActive(false);
        playerInput = GetComponent<PlayerInput>();
        weapon = 0;
    }

    public void GetWeapon()
    {
        nowLife[0] = weaponLife[0];
        nowLife[1] = weaponLife[1];

        raisePercent[0] = raise[0] / weaponLife[0];
        raisePercent[1] = raise[1] / weaponLife[1];

        pa.atc_damage = pa.damage + damage[0];
        wlv.WeaponLife(nowLife[weapon], weaponLife[weapon], b[weapon]);
        foreach (var eff in par)
            eff.startColor = color[0];
    }

    private void Update()
    {
        if (playerInput.actions["Interact"].WasPressedThisFrame() && !c)  
        {
            if (weapon == 0)
            {
                weapon = 1;
                wlv.WeaponLife(nowLife[1], weaponLife[1], b[1]);
                wlvSub.WeaponLife(nowLife[0], weaponLife[0], b[0]);
                pa.atc_damage = pa.damage + damage[1];
                foreach (var eff in par)
                    eff.startColor = color[1];
            }
            else
            {
                weapon = 0;
                wlv.WeaponLife(nowLife[0], weaponLife[0], b[0]);
                wlvSub.WeaponLife(nowLife[1], weaponLife[1], b[1]);
                pa.atc_damage = pa.damage + damage[0];
                foreach (var eff in par)
                    eff.startColor = color[0];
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

    void Using(int set)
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
                wlv.WeaponLife(nowLife[set], weaponLife[set], b[set]);
            }
        }
        if (nowLife[set] <= 0 && pa.enabled)    //武器が壊れた
        {
            nowLife[set] = 0;
            b[set] = true;
            pa.enabled = false;
            pc.enabled = true;
            wlv.WeaponLife(nowLife[set], weaponLife[set], b[set]);
        }
        if (!pa.enabled && nowLife[set] >= raisePercent[set])  //武器が修復された
        {
            pa.enabled = true;
            b[set] = false;
            wlv.WeaponLife(nowLife[set], weaponLife[set], b[set]);
        }
        if (b[set])
            pa.enabled = false;
    }

    void Hikagemno(int set)
    {
        if (weaponLife[set] != nowLife[set]) //武器の現在耐久値と最大耐久値が異なるなら実行
        {
            time[set] += Time.deltaTime;
            if (time[set] > timer[1])  //設定時間ごとに   
            {
                nowLife[set] += heal[set]; //設定値分を回復
                time[set] = 0;
                if (nowLife[set] >= weaponLife[set])
                    nowLife[set] = weaponLife[set];
                wlvSub.WeaponLife(nowLife[set], weaponLife[set], b[set]);
            }
        }
        if (b[set] && nowLife[set] >= raisePercent[set]) //武器が修復された
        {
            pa.enabled = true;
            b[set] = false;
            wlvSub.WeaponLife(nowLife[set], weaponLife[set], b[set]);
        }
    }

    public void UseWeapon(int damage) //攻撃が当たるタイミングで実行
    {
        nowLife[weapon] -= damage;
        time[weapon] = 0;
        wlv.WeaponLife(nowLife[weapon], weaponLife[weapon], b[weapon]);
    }

    IEnumerator ChangText()
    {
        yield return new WaitForSeconds(1);
        chang.SetActive(false);
        yield return new WaitForSeconds(2);
        c = false;
    }
}
