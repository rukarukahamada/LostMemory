using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class Enemy_HP_Manager : MonoBehaviour
{
    public int MAXHP = 500;
    private float MAXHPchange;//最大HPが変更されたかの確認用
    public float HPspeed = 0.05f;//HPの減少スピード
    public float HP;
    public Main_Enemy_HP Main_Enemy_HP;
    public Enemy_HP enemy_HP;
    private float previousHP;
    public GameObject Main_enemy_HP;
    public GameObject Enemy_HP;
    public GameObject  MainEnemyHP_Prefab;
    public GameObject  EnemyHP_Prefab;
    [SerializeField] public Transform hpBarAnchor;
    private Slider hpSlider;
    public GameObject enemy;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (HP <= 0 || HP > MAXHP)
        {
            HP = MAXHP;
        }
        MAXHPchange = MAXHP;
    }
    void Start()
    {
        HP = Mathf.Clamp(HP, 0, MAXHP);
        previousHP = HP;

        GameObject canvas = GameObject.Find("Enemy_HP_Canvas");

        if (canvas != null) 
        {
            Enemy_HP  = Instantiate(EnemyHP_Prefab, canvas.transform);
            //enemy_HP.transform.position = hpBarAnchor.position;
            //enemy_HP.transform.forward = Camera.main.transform.forward;
            enemy_HP = Enemy_HP.GetComponent<Enemy_HP>();
            //enemy_HP.name = enemy.name + "_HPBar";

            Main_enemy_HP = Instantiate(MainEnemyHP_Prefab, canvas.transform);
            //Main_Enemy_HP.transform.position = hpBarAnchor.position;
            //Main_Enemy_HP.transform.forward = Camera.main.transform.forward;
            Main_Enemy_HP = Main_enemy_HP.GetComponent<Main_Enemy_HP>();
            //Main_Enemy_HP.name = enemy.name + "_Main_HPBar";
        }
        else
        {
            Debug.Log("canvasが見つかりません");
        }

        UpdateHPBar();
        Main_Enemy_HP.main_Enemy_HP_Slider.value = HP;
        enemy_HP.enemy_HP_slider.value = HP;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs(previousHP - HP) > 0.01f) // 少しでも変更があれば
        {
            HP = Mathf.Clamp(HP, 0, MAXHP);
            UpdateHPBar();
            previousHP = HP;
        }

        if (enemy_HP.enemy_HP_slider.value > Main_Enemy_HP.main_Enemy_HP_Slider.value)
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

        

        if (Main_enemy_HP != null)
            Main_enemy_HP.transform.position = hpBarAnchor.position + new Vector3(0, 0, -1f);
        if (Enemy_HP != null)
            Enemy_HP.transform.position = hpBarAnchor.position + new Vector3(0, 0, -1f);

        if (Input.GetKeyDown(KeyCode.F))
        {
            HPwidth();
        }

        if (HP <= 0)
        {
            Destroy(gameObject);
            Destroy(Main_enemy_HP);
            Destroy(Enemy_HP);
            
        }
        if(hpSlider != null)
        {
            hpSlider.value = Mathf.Lerp(hpSlider.value, HP, HPspeed);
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
        if(Main_Enemy_HP != null && Main_Enemy_HP.main_Enemy_HP_Slider != null)
        {
            Main_Enemy_HP.main_Enemy_HP_Slider.maxValue = MAXHP;
            Main_Enemy_HP.main_Enemy_HP_Slider.value = HP;
        }

        if (enemy_HP != null && enemy_HP.enemy_HP_slider != null)
        {
            enemy_HP.enemy_HP_slider.maxValue = MAXHP;
            enemy_HP.enemy_HP_slider.value = HP;
        }
    }

    private void OnValidate()
    {
        HP = Mathf.Clamp(HP, 0, MAXHP);

#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif

        // null チェックを追加してから反映する
        if (Main_Enemy_HP != null && Main_Enemy_HP.main_Enemy_HP_Slider != null)
        {
            Main_Enemy_HP.main_Enemy_HP_Slider.maxValue = MAXHP;
            Main_Enemy_HP.main_Enemy_HP_Slider.value = HP;
        }

        if (enemy_HP != null && enemy_HP.enemy_HP_slider != null)
        {
            enemy_HP.enemy_HP_slider.maxValue = MAXHP;
            enemy_HP.enemy_HP_slider.value = HP;
        }
    }

}
