using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 武器の内部データ
/// </summary>
[CreateAssetMenu(menuName = "WeaponData/Data/Status")]

public class W_StatusData : W_BaseData
{
    [Header("攻撃力の追加値")] public int addDamage;
    [Header("最大耐久値")] public int maxEndurance;
    [Header("現在耐久値")] public int nowEndurance;
    [Header("回復量")] public int heal;
    [Header("復元割合(％)")] public int percent;
    [Header("ゲームオブジェクト")] public GameObject gameObject;
    [Header("エフェクトカラー")] public Color color;



}



