using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

/// <summary>
/// 武器の使用状態や破損状態を管理するクラス
/// </summary>
public class WeaponLife : MonoBehaviour
{
    [SerializeField] PlayerStatus playerStatus;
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
        if (playerStatus == null) playerStatus = GetComponent<PlayerStatus>();
        if (paSS == null) paSS = GetComponent<PlayerAttackSS>();
        c = false;
        b[0] = false;
        chang.SetActive(false);
        playerInput = GetComponent<PlayerInput>();
        weapon = 0;
        if (wlvSub == null) wlvSub = transform.Find("PlayerCanvas/UIsub").gameObject.GetComponent<WeaponLifeViewSub>();
        restArea =GetComponent<restArea>();
    }

    /// <summary>
    /// 武器の耐久値をHUDに適応
    /// </summary>
    /// <param name="i">装備番号</param>
    public void GetWeapon(int i)
    {
        nowLife[i] = weaponLife[i];

        raisePercent[i] = raise[i] * 0.01f * weaponLife[i];

        if (i == 0)
        {
            wlv.WeaponLife(nowLife[0], weaponLife[0], weaponImage[0], b[0]);

            SetScript(genre[0], 0);
        }
        else
            wlvSub.WeaponLife(nowLife[1], weaponLife[1],weaponImage[1], b[1]);
    }

    private void Update()
    {
        //休憩場所にいるなら、耐久値を即時回復する
        if (restArea.RestCheack)
        {
            nowLife[0] = weaponLife[0];
            nowLife[1] = weaponLife[1];
            return;
        }

        //武器を入れ替える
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

        //武器の装備状態によって処理を変える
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

    /// <summary>
    /// 使用している武器に対する処理
    /// </summary>
    /// <param name="set">装備番号</param>
    void Using(uint set)
    {
        //武器の現在耐久値と最大耐久値が異なるなら実行
        if (weaponLife[set] != nowLife[set])
        {
            time[set] += Time.deltaTime;
            //設定時間ごとに  
            if (time[set] > timer[0])  
            {
                nowLife[set] += heal[set]; //設定値分を回復
                time[set] = 0;
                if (nowLife[set] >= weaponLife[set])
                    nowLife[set] = weaponLife[set];
            }
        }
        //武器が壊れた
        if (nowLife[set] <= 0 && !b[set])  
        {
            nowLife[set] = 0;
            b[set] = true;
            WeaponOnOff(genre[set], false);
        }
        //武器が修復された
        if (b[set] && nowLife[set] >= raisePercent[set])  
        {
            WeaponOnOff(genre[set], true);
            b[set] = false;
        }
        else if(b[set])
            WeaponOnOff(genre[set], false);

        wlv.WeaponLife(nowLife[set], weaponLife[set], weaponImage[set], b[set]);
    }

    /// <summary>
    /// 使用していない武器に対する処理
    /// </summary>
    /// <param name="set">装備番号</param>
    void Hikagemno(int set)
    {
        //武器の現在耐久値と最大耐久値が異なるなら実行
        if (weaponLife[set] != nowLife[set]) 
        {
            time[set] += Time.deltaTime;
            //設定時間ごとに
            if (time[set] >= timer[1])     
            {
                //設定値分を回復
                nowLife[set] += heal[set]; 
                time[set] = 0;
                if (nowLife[set] >= weaponLife[set])
                    nowLife[set] = weaponLife[set];
                wlvSub.WeaponLife(nowLife[set], weaponLife[set], weaponImage[set], b[set]);
            }
        }
        //武器が修復された
        if (b[set] && nowLife[set] >= raisePercent[set]) 
        {
            b[set] = false;
            wlvSub.WeaponLife(nowLife[set], weaponLife[set], weaponImage[set], b[set]);
        }
    }

    /// <summary>
    /// 武器の耐久値を減らす
    /// </summary>
    /// <param name="damage">減らす耐久値</param>
    public void UseWeapon(int damage)
    {
        nowLife[weapon] -= damage;
        time[weapon] = 0;
        wlv.WeaponLife(nowLife[weapon], weaponLife[weapon], weaponImage[weapon], b[weapon]);
    }

    /// <summary>
    /// 入れ替えたときに文字を数秒間表示する 切り替えのクールタイムも補っている
    /// </summary>
    IEnumerator ChangText()
    {
        yield return new WaitForSeconds(0.5f);
        chang.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        c = false;
    }

    /// <summary>
    /// 使用している武器に応じて、スクリプトに情報を渡す
    /// </summary>
    /// <param name="genre">武器種</param>
    /// <param name="ms">装備番号</param>
    public void SetScript(int genre, int ms)
    {
        paGS.enabled = genre == (int)WeaponGenre.GreatSword;
        paSS.enabled = genre == (int)WeaponGenre.StraightSword;

        switch (genre) //武器種ごとに実行するコードを変える
        {
            case 0:
                paGS.atc_damage = playerStatus.damage + damage[ms];
                paGS.SetColor(color[ms]);
                break;

            case 1:
                paSS.atc_damage = playerStatus.damage + damage[ms];
                paSS.SetColor(color[ms]);
                break;
        }
        if(paGS.enabled&&paSS.enabled)
            Debug.LogError("このテキストが出るのはおかしいよ");
    }

    /// <summary>
    /// 装備している武器の破損状態で、スクリプトを有効無効を切り替える
    /// </summary>
    /// <param name="genre">武器種</param>
    /// <param name="onOff">使用状況</param>
    void WeaponOnOff(int genre,bool onOff)
    {
        switch (genre)
        {
            case 0: paGS.enabled = onOff; break;
            case 1: paSS.enabled = onOff; break;
        }
    }
}
