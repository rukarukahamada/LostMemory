using UnityEngine;
using System.Collections;
public class Enemy_HP_Manager : MonoBehaviour
{
    public int MAXHP = 500;
    private float MAXHPchange;//最大HPが変更されたかの確認用
    public float HPspeed = 0.05f;//HPの減少スピード
    public float HP;
    public Main_Enemy_HP Main_Enemy_HP;
    public Enemy_HP enemy_HP;
    private float previousHP;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        HP = MAXHP;
        MAXHPchange = MAXHP;

        
    }
    void Start()
    {
        if(HP <= 0 || HP > MAXHP)
        {
            HP = MAXHP;
        }
        previousHP = HP;
        UpdateHPBar();
        Main_Enemy_HP.main_Enemy_HP_Slider.value = MAXHP;
        enemy_HP.enemy_HP_slider.value = MAXHP;
        enemy_HP.Enemy_HP_transform.anchorMin = new Vector2(0f, 0.5f);
        enemy_HP.Enemy_HP_transform.anchorMax = new Vector2(0f, 0.5f);
        enemy_HP.Enemy_HP_transform.pivot = new Vector2(0f, -5f);
        enemy_HP.Enemy_HP_transform.anchoredPosition = new Vector2(200, 260);
    }

    // Update is called once per frame
    void Update()
    {
        if (HP != previousHP)
        {
            HP = Mathf.Clamp(HP, 0, MAXHP);
            UpdateHPBar();
            previousHP = HP;
        }
        if(enemy_HP.enemy_HP_slider.value > Main_Enemy_HP.main_Enemy_HP_Slider.value)
        {
            StartCoroutine(WaitAndExecute());
        }

        if(MAXHP != MAXHPchange)
        {
            float hp = MAXHP - MAXHPchange;
            HPspeed = MAXHP / 10000;
            MAXHPchange = MAXHP;
            Main_Enemy_HP.main_Enemy_HP_Slider.maxValue = MAXHP;
            enemy_HP.enemy_HP_slider.maxValue = MAXHP;
        }

        if (HP > MAXHP)
        {
            HP = MAXHP;
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            HPwidth();
        }

        if (HP <= 0)
        {
            Destroy(gameObject);
        }
    }

    IEnumerator WaitAndExecute()
    {


        yield return new WaitForSeconds(1f); // 1秒待つ

        // ここに1秒後に実行したい処理を書く
        if (enemy_HP.enemy_HP_slider.value > Main_Enemy_HP.main_Enemy_HP_Slider.value)
        {

            enemy_HP.enemy_HP_slider.value -= 0.05f;
        }
    }
    public void HPwidth() //HPバーを伸ばす
    {
        //灰色のゲージの方
        Vector2 size = enemy_HP.Enemy_HP_transform.sizeDelta;
        size.x = MAXHP;
        enemy_HP.Enemy_HP_transform.sizeDelta = size;

        //赤色のゲージの方
        Vector2 size_Main = Main_Enemy_HP.Main_E_HP_transform.sizeDelta;
        size_Main.x = MAXHP;
        Main_Enemy_HP.Main_E_HP_transform.sizeDelta = size_Main;
    }
    void UpdateHPBar()
    {
        if(Main_Enemy_HP.main_Enemy_HP_Slider != null)
        {
            Main_Enemy_HP.main_Enemy_HP_Slider.maxValue = MAXHP;
            Main_Enemy_HP.main_Enemy_HP_Slider.value = HP;
        }
    }
}
