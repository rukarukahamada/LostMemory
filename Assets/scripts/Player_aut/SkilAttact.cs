using UnityEngine;
using UnityEngine.InputSystem;

public class SkilAttact : MonoBehaviour
{
    [SerializeField,Header("必要な耐久値")] int reduceWeapon;
    PlayerStatus playerData;
    WeaponLife weaponLife;
    PlayerInput playerInput;
    W_StatusDataStore data;

    float skillTimer = 0.25f;
    float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerData = GetComponent<PlayerStatus>();
        weaponLife = GetComponent<WeaponLife>();
        data = GetComponent<W_StatusDataStore>();
        playerInput = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    { 
        if (playerInput == null) return;

        if(playerData.condition != 1)
        {
            timer = 0;
            return;
        }

        bool push = playerInput.actions["skilattack"].IsPressed();
        if (push)
            timer += Time.deltaTime;
        else if (timer != 0)
        {
            if (timer < skillTimer)
                Light();
            else
                Heavy();
            timer = 0;
        }
    }

    void Light()
    {
        /*
         GameObject skill=data.FindWithID(weaponlife.weaponID[weaponLife.weapon]).skillEffect; //スキルオブジェを取得
         */
        Debug.Log("スキル攻撃 解放");
    }

    void Heavy()
    {
        Debug.Log("スキル攻撃 崩壊");
    }
}