using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;


public class BossHP : MonoBehaviour
{
    public Enemy_HP_Manager hpManager;  // ★ 必須：連動元（Enemy_HP_Manager）
    public BossSpawn bossSpawn;
    public Main_Enemy_HP Main_Enemy_HP; // 赤バー
    public Enemy_HP enemy_HP;          // 灰バー
    public Slider bossSlider;

    public GameObject Boss;

    public TMP_Text BossNameText;
    public string bossName = "Boss";

    private float previousHP;          // HP変化検知用
    private float previousMaxHP;       // MAXHP変化検知用

    public float HPspeed = 0.05f; // 灰バーの追従速度

    public FadeUIController fadeUI;


    
    void Awake()
    {
        if (hpManager == null)
        {
            Debug.LogError("BossHP に Enemy_HP_Manager が設定されていません");
            return;
        }

        // 初期同期
        previousHP = hpManager.HP;
        previousMaxHP = hpManager.MAXHP;

        UpdateHPBar();

        hpManager.OnBossDead += OnBossDead;

        BossNameText.text = bossName;
    }

    void Update()
    {
        if (hpManager == null) return;

        // ★ Enemy_HP_Manager の HP が変化したら更新
        if (Mathf.Abs(previousHP - hpManager.HP) > 0.01f)
        {
            UpdateHPBar();
            previousHP = hpManager.HP;
        }

        // ★ Enemy_HP_Manager の MAXHP が変わったらスライダーの最大値を更新
        if (Mathf.Abs(previousMaxHP - hpManager.MAXHP) > 0.01f)
        {
            Main_Enemy_HP.main_Enemy_HP_Slider.maxValue = hpManager.MAXHP;
            enemy_HP.enemy_HP_slider.maxValue = hpManager.MAXHP;
            previousMaxHP = hpManager.MAXHP;
        }

        // ★ 灰バーの追従アニメ処理
        if (enemy_HP.enemy_HP_slider.value > Main_Enemy_HP.main_Enemy_HP_Slider.value)
        {
            StartCoroutine(DelayGrayBar());
        }

        if (previousHP <= 0)
        {
            OnBossDead();
            Destroy(Boss);
            bossSpawn.invisibleWall.SetActive(false);
        }
    }

    // 灰バーをゆっくり減らす
    IEnumerator DelayGrayBar()
    {
        yield return new WaitForSeconds(1f);

        if (enemy_HP.enemy_HP_slider.value > Main_Enemy_HP.main_Enemy_HP_Slider.value)
        {
            enemy_HP.enemy_HP_slider.value -= HPspeed;
        }
    }

    // HPバーの更新（Enemy_HP_Manager の値をそのまま使う）
    void UpdateHPBar()
    {
        if (Main_Enemy_HP != null)
        {
            Main_Enemy_HP.main_Enemy_HP_Slider.maxValue = hpManager.MAXHP;
            Main_Enemy_HP.main_Enemy_HP_Slider.value = hpManager.HP;
        }

        if (enemy_HP != null)
        {
            enemy_HP.enemy_HP_slider.maxValue = hpManager.MAXHP;
            enemy_HP.enemy_HP_slider.value = hpManager.HP;
        }
    }
    public void SetHP(float hp, float maxHp)
    {
        bossSlider.maxValue = maxHp;
        bossSlider.value = hp;
    }

    void OnBossDead()
    {
        fadeUI.PlayFade("Boss Defeated!");
        bossSpawn.invisibleWall.SetActive(false);
        Debug.Log("ボス撃破");
        this.enabled = false;
        Destroy(gameObject);
    }
}
