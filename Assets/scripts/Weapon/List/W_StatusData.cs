using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 武器の内部データ
/// </summary>
[CreateAssetMenu(menuName = "WeaponData/Data/Status")]

public class W_StatusData : W_BaseData
{
    [Header("攻撃力の追加値"),SerializeField] int addDamage;
    public int AddDamage => addDamage;

    [Header("最大耐久値"), SerializeField] int maxEndurance;
    public int MaxEndurance => maxEndurance;

    [Header("現在耐久値"), SerializeField] int nowEndurance;

    [Header("回復量")] int heal;
    public int Heal => heal;

    [Header("復元割合(％)"), SerializeField] int percent;
    public int Percent => percent;

    [Header("ゲームオブジェクト"), SerializeField] GameObject gearObj;
    public GameObject GearList => gearObj;
    [Header("ゲームオブジェクト"), SerializeField] GameObject menuObj;
    public GameObject MenuList => menuObj;

    [Header("エフェクトカラー"), SerializeField] Color color;
    public Color Color => color;

    [Header("武器アイコン"), SerializeField] Sprite image;
    public Sprite Image => image;

}



