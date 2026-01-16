using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;


/// <summary>
/// 武器の内部データ
/// </summary>
[CreateAssetMenu(menuName = "WeaponData/Data/Status")]

public class W_StatusData : W_BaseData
{
    public enum WeaponGenre
    {
        大剣 = 0,
        直剣 = 1
    }

    [Header("説明"), SerializeField, Multiline(3)] string info;
    public string Info => info;

    [Header("攻撃力の追加値"),SerializeField] int addDamage;
    public int AddDamage => addDamage;

    [Header("武器種"),SerializeField] WeaponGenre weaponGenre;
    public int Genre => (int)weaponGenre;

    [Header("最大耐久値"), SerializeField] int maxEndurance;
    public int MaxEndurance => maxEndurance;

    [Header("回復量"), SerializeField] int heal;
    public int Heal => heal;

    [Header("復元割合(％)"), SerializeField] int percent;
    public int Percent => percent;

    [Header("装備欄"), SerializeField] GameObject gearObj;
    public GameObject GearList => gearObj;

    [Header("アイテム欄"), SerializeField] GameObject inveObj;
    public GameObject MenuList => inveObj;

    [Header("スキル 解放"), SerializeField] GameObject lightSkilObj;
    public GameObject LightSkilObj => lightSkilObj;

    [Header("スキル 崩壊"), SerializeField] GameObject heavySkilObj;
    public GameObject HeavySkilObj => heavySkilObj;

    [Header("エフェクトカラー"), SerializeField] Color color;
    public Color Color => color;

    [Header("武器アイコン"), SerializeField] Sprite image;
    public Sprite Image => image;

}



