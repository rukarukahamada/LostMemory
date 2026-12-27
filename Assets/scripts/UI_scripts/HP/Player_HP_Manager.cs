using UnityEngine;
using System.Collections;
using Cysharp.Threading.Tasks;
using System.Threading.Tasks;

public class Player_HP_Manager : MonoBehaviour
{
    public int MAXHP = 500;//プレイヤーの初期HP
    private float MAXHPchange;//最大HPが変更されたかの確認用
    public float HPspeed = 0.05f;//HPの減少スピード
    public float HP;
    public Main_Player_HP Main_Player_HP;
    public Player_HP player_HP;

    [SerializeField]
    GameObject Player;
    private PlayerController PlayerControler;

    PlayerController plsc;
    //private 敵のスクリプト

    private void Awake()
    {
        PlayerControler = GetComponent<PlayerController>();


        HP = MAXHP;
        MAXHPchange = MAXHP;

        plsc = Player.GetComponent<PlayerController>();
        plsc.hp = MAXHP;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Main_Player_HP.main_player_HP_slider.value = MAXHP;
        player_HP.player_HP_slider.value = MAXHP;
        /*player_HP.Player_HP_transform.anchorMin = new Vector2(0f, 0.5f);　　//HPバーの位置を変更したいのでコメントアウト
        player_HP.Player_HP_transform.anchorMax = new Vector2(0f, 0.5f);
        player_HP.Player_HP_transform.pivot = new Vector2(0f, -5f);
        player_HP.Player_HP_transform.anchoredPosition = new Vector2(200, 260);
        */
    }

    // Update is called once per frame
    void Update()
    {
        Main_Player_HP.main_player_HP_slider.value = plsc.hp;


        if (player_HP.player_HP_slider.value > plsc.hp)
        {
            Exe();///
        }

        if (MAXHP != MAXHPchange)
        {
            float hp = MAXHP - MAXHPchange;
            HPspeed = MAXHP / 10000;
            MAXHPchange = MAXHP;
            Main_Player_HP.main_player_HP_slider.maxValue = MAXHP;
            player_HP.player_HP_slider.maxValue = MAXHP;
        }
        if (HP > MAXHP)
        {
            HP = MAXHP;
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            HPwidth();
        }
    }

    public async Task Exe()
    {
        await WaitAndExe();
    }
    public async UniTask WaitAndExe()
    {
        await UniTask.Yield(PlayerLoopTiming.Update);
        if (player_HP.player_HP_slider.value > plsc.hp)
        {

            player_HP.player_HP_slider.value -= 0.05f;
        }
    }

    IEnumerator WaitAndExecute()
    {


        yield return new WaitForSeconds(1f); // 1秒待つ

        // ここに1秒後に実行したい処理を書く
        if (player_HP.player_HP_slider.value > plsc.hp)
        {

            player_HP.player_HP_slider.value -= 0.05f;
        }
    }
    public void HPwidth() //HPバーを伸ばす
    {
        //灰色のゲージの方
        Vector2 size = player_HP.Player_HP_transform.sizeDelta;
        size.x = MAXHP;
        player_HP.Player_HP_transform.sizeDelta = size;

        //赤色のゲージの方
        Vector2 size_Main = Main_Player_HP.Main_P_HP_transform.sizeDelta;
        size_Main.x = MAXHP;
        Main_Player_HP.Main_P_HP_transform.sizeDelta = size_Main;
    }
    //public void 

    void OnDestroy()//集団ボス戦用　敵死亡時処理
    {
        FindObjectOfType<WaveController>()?.NotifyEnemyDead(gameObject);
    }
}
