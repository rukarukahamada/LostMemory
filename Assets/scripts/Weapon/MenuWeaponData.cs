using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 武器データを保管するクラス　装備できる武器一覧に使用
/// </summary>
public class MenuWeaponData : MonoBehaviour
{
    [Header("ID")] public int ID;
    Text nameText;
    public int attack;
    public int max;
    public int heal;
    public int healP;
    public int type;

    private void Start()
    {
        nameText = transform.GetChild(0).GetComponent<Text>();
        WeaponDataStore store = GameObject.Find("player ex").GetComponent<WeaponDataStore>();
        WeaponData data = store.FindWithID(ID);
        nameText.text = data.Name;
        attack = data.AddDamage;
        max = data.MaxEndurance;
        heal = data.Heal;
        healP = data.Percent;
        type = data.Genre;
    }
}