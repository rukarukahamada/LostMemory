using UnityEngine;
using UnityEngine.UI;

public class BossHPBar : MonoBehaviour
{
    [SerializeField] private Slider Main_Boss_HP;    // 現在HP用
    [SerializeField] private Slider Boss_HP;   // 遅延HP用

    private float maxHP;
    private float currentHP;
    private float delayedHP;

    [SerializeField] private float lerpSpeed = 0.5f; // グレーが追従するスピード

    void Start()
    {
        // 初期化
        maxHP = 1000f;  // 最大HP（適宜変更）
        currentHP = maxHP;
        delayedHP = maxHP;
        Main_Boss_HP.maxValue = maxHP;
        Boss_HP.maxValue = maxHP;

        Main_Boss_HP.value = currentHP;
        Boss_HP.value = delayedHP;
    }

    void Update()
    {
        // グレーのスライダーを現在HPに追従させる
        delayedHP = Mathf.Lerp(delayedHP, currentHP, lerpSpeed * Time.deltaTime);

        // スライダーの更新
        Main_Boss_HP.value = currentHP;
        Boss_HP.value = delayedHP;
    }

    public void SetMaxHP(float max)
    {
        maxHP = max;
        Main_Boss_HP.maxValue = max;
        Boss_HP.maxValue = max;
        currentHP = max;
        delayedHP = max;

        Main_Boss_HP.value = currentHP;
        Boss_HP.value = delayedHP;
    }

    public void SetHP(float hp)
    {
        currentHP = Mathf.Clamp(hp, 0, maxHP);
    }
}
