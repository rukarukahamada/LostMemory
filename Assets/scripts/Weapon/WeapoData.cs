using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Windows;

public class WeapoData : MonoBehaviour
{
    [Header("ID")] public int ID;
    Text nameText;
    public int attack;
    public int max;
    public int heal;
    public int healP;

    private void Start()
    {
        nameText = transform.GetChild(0).GetComponent<Text>();
        W_StatusDataStore store = GameObject.Find("player ex").GetComponent<W_StatusDataStore>();
        W_StatusData data = store.FindWithID(ID);
        nameText.text = data.Name;
        attack = data.addDamage;
        max = data.maxEndurance;
        heal = data.heal;
        healP = data.percent;
    }
}