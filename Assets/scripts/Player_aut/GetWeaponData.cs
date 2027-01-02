using UnityEngine;

/// <summary>
/// 現在装備している武器の情報を受け取り、保持するクラス
/// </summary>
public class GetWeaponData : MonoBehaviour
{
    [SerializeField] public int main = 0;
    [SerializeField] public int sub = 1;
    [SerializeField] WeaponDataStore data;
    [SerializeField] WeaponLife weaponLife;

    WeaponData[] weaponData = new WeaponData[2];
    private void Start()
    {
        main  = 1;
        sub  = 2;

        SetData(0);
        SetData(1);
    }

    /// <summary>
    /// 武器データを受け取り、保持する
    /// </summary>
    /// <param name="i">装備番号</param>
    public void SetData(int i)
    {
        if (i == 0)
        {
            weaponData[0] = data.FindWithID(main);
            weaponLife.weaponID[0] = main;
        }
        else
        {
            weaponData[1] = data.FindWithID(sub);
            weaponLife.weaponID[1] = sub;
        }

        weaponLife.genre[i] = weaponData[i].Genre;
        weaponLife.damage[i] = weaponData[i].AddDamage;
        weaponLife.weaponLife[i] = weaponData[i].MaxEndurance;
        weaponLife.heal[i] = weaponData[i].Heal;
        weaponLife.raise[i] = weaponData[i].Percent;
        weaponLife.color[i] = weaponData[i].Color;
        weaponLife.weaponImage[i] = weaponData[i].Image;
        weaponLife.GetWeapon(i);
    }
}
