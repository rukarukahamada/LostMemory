using UnityEngine;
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

    PlayerController plsc;
    //private 敵のスクリプト

    private void Awake()
    {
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

    void OnDestroy()//集団ボス戦用　敵死亡時処理
    {
        FindObjectOfType<WaveController>()?.NotifyEnemyDead(gameObject);
    }
}
