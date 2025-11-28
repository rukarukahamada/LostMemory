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
        greatSword = 0,
        straightSwoad = 1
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

    [Header("ゲームオブジェクト"), SerializeField] GameObject gearObj;
    public GameObject GearList => gearObj;

    [Header("ゲームオブジェクト"), SerializeField] GameObject inveObj;
    public GameObject MenuList => inveObj;

    [Header("エフェクトカラー"), SerializeField] Color color;
    public Color Color => color;

    [Header("武器アイコン"), SerializeField] Sprite image;
    public Sprite Image => image;

}



