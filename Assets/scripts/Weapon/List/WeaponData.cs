using UnityEngine;

/// <summary>
/// 武器の内部データ
/// </summary>
[CreateAssetMenu(menuName = "WeaponData/Data/WeaponData")]
public class WeaponData : BaseData
{
    [Header("説明"), SerializeField, Multiline(3)] string info;
    [Header("攻撃力の追加値"),SerializeField] int addDamage;
    [Header("武器種"),SerializeField] WeaponGenre weaponGenre;
    [Header("最大耐久値"), SerializeField] int maxEndurance;
    [Header("回復量"), SerializeField] int heal;
    [Header("復元割合(％)"), SerializeField] int percent;
    [Header("装備欄"), SerializeField] GameObject gearObj;
    [Header("アイテム欄"), SerializeField] GameObject inveObj;
    [Header("スキル 解放"), SerializeField] GameObject lightSkillObj;
    [Header("スキル 崩壊"), SerializeField] GameObject heavySkillObj;
    [Header("エフェクトカラー"), SerializeField] Color color;
    [Header("武器アイコン"), SerializeField] Sprite image;

    /// <summary>
    /// 説明
    /// </summary>
    public string Info => info;
    /// <summary>
    /// 攻撃力
    /// </summary>
    public int AddDamage => addDamage;
    /// <summary>
    /// 武器種
    /// </summary>
    public int Genre => (int)weaponGenre;
    /// <summary>
    /// 最大耐久値
    /// </summary>
    public int MaxEndurance => maxEndurance;
    /// <summary>
    /// 回復量
    /// </summary>
    public int Heal => heal;
    /// <summary>
    /// 復活割合
    /// </summary>
    public int Percent => percent;
    /// <summary>
    /// 装備欄
    /// </summary>
    public GameObject GearList => gearObj;
    /// <summary>
    /// アイテム欄
    /// </summary>
    public GameObject MenuList => inveObj;
    /// <summary>
    /// 解放オブジェクト
    /// </summary>
    public GameObject LightSkillObj => lightSkillObj;
    /// <summary>
    /// 崩壊オブジェクト
    /// </summary>
    public GameObject HeavySkillObj => heavySkillObj;
    /// <summary>
    /// エフェクトカラー
    /// </summary>
    public Color Color => color;
    /// <summary>
    /// アイコン
    /// </summary>
    public Sprite Image => image;

}
