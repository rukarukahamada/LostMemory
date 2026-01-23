using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;

public class Enemy_HP_Manager : MonoBehaviour
{
    [Header("ボスかどうか")]
    public bool isBoss = false;
    public int MAXHP = 500; // 敵の最大HP
    private float MAXHPchange; // 最大HPが変更されたかの確認用（変更時にUIを更新する）
    public float HPspeed = 0.05f; // HPバーの減少速度（滑らかに減るアニメ演出用）
    public float HP; // 現在のHP

    public Main_Enemy_HP Main_Enemy_HP; // 赤色の即時HPバーを管理するスクリプト
    public Enemy_HP enemy_HP; // 灰色のディレイHPバーを管理するスクリプト

    private float previousHP; // 前フレームのHP（変化検知用）

    public GameObject Main_enemy_HP; // 赤バーのゲームオブジェクト（実体）
    public GameObject Enemy_HP; // 灰バーのゲームオブジェクト（実体）

    public GameObject MainEnemyHP_Prefab; // 赤バーのプレハブ
    public GameObject EnemyHP_Prefab; // 灰バーのプレハブ

    // ★ボスHPバースクリプト（赤バー + 灰バー）への参照
    public BossHP bossHPBar;
    public GameObject BossHPbar;

    public event Action OnBossDead;

    [SerializeField] public Transform hpBarAnchor; // HPバーの表示位置（敵の頭上など）

    bool muteki;

    // 初期化処理（Startより先に呼ばれる）
    private void Awake()
    {
        EnemyHPSet();

        // HPの初期値が不正な場合、MAXHPに設定
        if (HP <= 0 || HP > MAXHP)
        {
            HP = MAXHP;
        }

        // MAXHPの初期値を保存（あとで比較用）
        MAXHPchange = MAXHP;
    }

    // 
    public void EnemyHPSet()
    {
        HP = Mathf.Clamp(HP, 0, MAXHP);
        previousHP = HP;
        muteki = false;

        // ★ ボスなら通常敵用HPバーを生成しない
        if (isBoss)
        {
            // BossHP 初期化だけ
            if (bossHPBar != null)
            {
                bossHPBar.SetHP(HP, MAXHP);
            }
            return;
        }

        // ===== ここから通常敵用 =====
        GameObject canvas = GameObject.Find("Enemy_HP_Canvas");

        if (Main_enemy_HP != null) Destroy(Main_enemy_HP);
        if (Enemy_HP != null) Destroy(Enemy_HP);

        if (canvas != null)
        {
            Main_enemy_HP = Instantiate(MainEnemyHP_Prefab, canvas.transform);
            Main_Enemy_HP = Main_enemy_HP.GetComponent<Main_Enemy_HP>();

            Enemy_HP = Instantiate(EnemyHP_Prefab, canvas.transform);
            enemy_HP = Enemy_HP.GetComponent<Enemy_HP>();
        }

        UpdateHPBar();
    }

    public void HPdestroy()
    {
        // HPバーの削除
        if (Main_enemy_HP != null)
        {
            Destroy(Main_enemy_HP); // 赤バー削除
        }
        if (Enemy_HP != null)
        {
            Destroy(Enemy_HP); // 灰バー削除
        }
    }

    // 毎フレーム実行される更新処理
    void Update()
    {
        // HPが変更されたらバーを更新
        if (Mathf.Abs(previousHP - HP) > 0.01f)
        {
            if (muteki)
                HP = previousHP;
            HP = Mathf.Clamp(HP, 0, MAXHP);

            UpdateHPBar();
            previousHP = HP;

            // ★ Boss HPバーも更新
            if (bossHPBar != null)
            {
                bossHPBar.SetHP(HP, MAXHP);
            }
            muteki = true;
            StartCoroutine(MutekiTime());
        }

        // 灰色バーが赤色バーより大きい場合、ゆっくり追従させる（演出）
        if (enemy_HP.enemy_HP_slider.value > Main_Enemy_HP.main_Enemy_HP_Slider.value)
        {
            StartCoroutine(WaitAndExecute());
        }

        // MAXHPが変更されたらUIを更新（例：ボスフェーズ変化）
        if (MAXHP != MAXHPchange)
        {
            float hp = MAXHP - MAXHPchange;
            HPspeed = MAXHP / 10000; // HPが大きいほどスピードも上げる
            MAXHPchange = MAXHP;

            // HPバーの最大値を更新
            if (BossHPbar != null)
            {
                Main_Enemy_HP.main_Enemy_HP_Slider.maxValue = MAXHP;
                enemy_HP.enemy_HP_slider.maxValue = MAXHP;
            }
        }

        // HPがMAXHPを超えてしまったら調整（例：回復）
        if (HP > MAXHP)
        {
            HP = MAXHP;
        }

        //------------------------------------------------------------
        // HPバーを敵の上に追従させる（Z軸方向に少し前に出す）
        if (!isBoss)
        {
            if (Main_enemy_HP != null)
                Main_enemy_HP.transform.position = hpBarAnchor.position + new Vector3(0, 0, -1f);

            if (Enemy_HP != null)
                Enemy_HP.transform.position = hpBarAnchor.position + new Vector3(0, 0, -1f);
        }
        
        //------------------------------------------------------------

        // Fキーを押すとHPバーのサイズを最大HPに合わせて拡大（デバッグ用）
        if (Input.GetKeyDown(KeyCode.F))
        {
            HPwidth();
        }
        //----------------------------------------------------------
        // HPが0以下になったら敵本体とHPバーを破壊
        if (HP <= 0)
        {
            OnBossDead?.Invoke();

            // HPバー削除
            if (Main_enemy_HP != null)
                Destroy(Main_enemy_HP);

            if (Enemy_HP != null)
                Destroy(Enemy_HP);

            if (BossHPbar != null)
                Destroy(BossHPbar);

            // ★ 最後に敵本体を破壊
            Destroy(gameObject);
        }
        //----------------------------------------------------------
    }

    // HP減少演出用の遅延処理（灰色バーがゆっくり減る）
    IEnumerator WaitAndExecute()
    {
        yield return new WaitForSeconds(1f); // 1秒待つ

        // 灰色バーを0.05ずつ減らす
        if (enemy_HP.enemy_HP_slider.value > Main_Enemy_HP.main_Enemy_HP_Slider.value)
        {
            enemy_HP.enemy_HP_slider.value -= 0.05f;
        }
    }

    // HPバーの横幅（サイズ）を最大HPに合わせて変更
    public void HPwidth()
    {
        // 灰色バーの幅変更
        Vector2 size = enemy_HP.Enemy_HP_transform.sizeDelta;
        size.x = MAXHP;
        enemy_HP.Enemy_HP_transform.sizeDelta = size;

        // 赤色バーの幅変更
        Vector2 size_Main = Main_Enemy_HP.Main_E_HP_transform.sizeDelta;
        size_Main.x = MAXHP;
        Main_Enemy_HP.Main_E_HP_transform.sizeDelta = size_Main;
    }

    // HPバーの数値を更新
    void UpdateHPBar()
    {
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

    // エディタ上で値を変更したときにHPバーに即反映する
    private void OnValidate()
    {
        HP = Mathf.Clamp(HP, 0, MAXHP);

#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif

        // スライダーに現在のHPとMAXHPを反映
        if (Main_Enemy_HP != null && Main_Enemy_HP.main_Enemy_HP_Slider != null)
        {
            Main_Enemy_HP.main_Enemy_HP_Slider.maxValue = MAXHP;
            Main_Enemy_HP.main_Enemy_HP_Slider.value = HP;  // ここで値を更新
        }

        if (enemy_HP != null && enemy_HP.enemy_HP_slider != null)
        {
            enemy_HP.enemy_HP_slider.maxValue = MAXHP;
            enemy_HP.enemy_HP_slider.value = HP;  // ここで値を更新
        }
    }

    public void ResetHP()
    {
        HP = MAXHP;
        previousHP = HP;
        MAXHPchange = MAXHP;

        // 通常HPバー更新
        UpdateHPBar();

        // ボスHPバー更新
        if (bossHPBar != null)
        {
            bossHPBar.SetHP(HP, MAXHP);
        }

        Debug.Log("Enemy HP Reset");
    }

    IEnumerator MutekiTime()
    {
        yield return new WaitForSeconds(0.15f);
        muteki = false;
    }

    void OnDestroy()
    {
        FindObjectOfType<WaveController>()?.NotifyEnemyDead(gameObject);
    }

}