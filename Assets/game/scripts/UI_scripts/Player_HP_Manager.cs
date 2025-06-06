using UnityEngine;
using System.Collections;

public class Player_HP_Manager : MonoBehaviour
{
    public float MAXHP = 500f;//プレイヤーの初期HP
    public float HP;
    public Main_Player_HP Main_Player_HP;
    public Player_HP player_HP;
    [SerializeField]
    private GameObject Player;
    private PlayerControler PlayerControler;
    //private 敵のスクリプト

    private void Awake()
    {
        PlayerControler = GetComponent<PlayerControler>();
        
        Player = GameObject.Find("Main_Player_HP");
        HP = MAXHP;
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
        Main_Player_HP.main_player_HP_slider.value = HP;


        if(player_HP.player_HP_slider.value>HP)
        {
            StartCoroutine(WaitAndExecute());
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
