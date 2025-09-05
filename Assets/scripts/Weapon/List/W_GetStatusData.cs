using System.Linq;
using UnityEngine;

public class W_GetStatusData : MonoBehaviour
{
    [SerializeField] int main = 0;
    [SerializeField] int sub = 1;
    int backMain;
    int backSub;
    [SerializeField] W_StatusDataStore data;
    [SerializeField] WeaponLife weaponLife;

    W_StatusData[] weaponData = new W_StatusData[2];

    private void Start()
    {
        main = backMain = 1;
        sub = backSub = 2;

        weaponData[0] = data.FindWithID(main);
        weaponData[1] = data.FindWithID(sub);

        SetData(0);
        SetData(1);

        weaponLife.GetWeapon();
    }

    void SetData(int i)
    {
        weaponLife.weaponName[i] = weaponData[i].Name;
        weaponLife.damage[i] = weaponData[i].addDamage;
        weaponLife.weaponLife[i] = weaponData[i].maxEndurance;
        weaponLife.heal[i] = weaponData[i].heal;
        weaponLife.raise[i] = weaponData[i].percent;
    }
}
