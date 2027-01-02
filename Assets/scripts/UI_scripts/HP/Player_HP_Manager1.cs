using UnityEngine;
using System.Collections;

public class Player_HP_Manager1: MonoBehaviour
{
    public float MAXHP = 500f;//プレイヤーの初期HP
    private float MAXHPchange;//最大HPが変更されたかの確認用
    public float HPspeed = 0.05f;//HPの減少スピード
    public float HP;
    public Main_Player_HP Main_Player_HP;
    public Player_HP player_HP;
    [SerializeField]

    private void Awake()
    {
        HP = MAXHP;
        MAXHPchange = MAXHP;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Main_Player_HP.main_player_HP_slider.value = MAXHP;
        player_HP.player_HP_slider.value = MAXHP;
        player_HP.Player_HP_transform.anchorMin = new Vector2(0f, 0.5f);
        player_HP.Player_HP_transform.anchorMax = new Vector2(0f, 0.5f);
        player_HP.Player_HP_transform.pivot = new Vector2(0f, -5f);
        player_HP.Player_HP_transform.anchoredPosition = new Vector2(240, 0);
    }

    // Update is called once per frame
    void Update()
    {
        Main_Player_HP.main_player_HP_slider.value = HP;

        if(player_HP.player_HP_slider.value>HP)
        {
            StartCoroutine(WaitAndExecute());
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


    IEnumerator WaitAndExecute()
    {
        yield return new WaitForSeconds(1f); // 1秒待つ
        
        // ここに1秒後に実行したい処理を書く
        if (player_HP.player_HP_slider.value > HP)
        {

            player_HP.player_HP_slider.value -= 0.05f;
        }
    }
}
