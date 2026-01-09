using UnityEngine;
using UnityEngine.InputSystem;

public class SkilAttact : MonoBehaviour
{
    [SerializeField,Header("必要な耐久値")] int reduceWeapon;
    PlayerStatus playerData;
    WeaponLife weaponLife;
    PlayerInput playerInput;
    W_StatusDataStore data;
    W_GetStatusData getID;

    float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerData = GetComponent<PlayerStatus>();
        weaponLife = GetComponent<WeaponLife>();
        data = GetComponent<W_StatusDataStore>();
        getID = GetComponent<W_GetStatusData>();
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
        if(playerInput.actions["Roll"].WasPressedThisFrame())
        {
            push = false;
            timer = 0;
        }
        if (push)
            timer += Time.deltaTime;
        else if (timer != 0)
        {
            if (timer < 0.25f)
                Light();
            else
                Heavy();
            timer = 0;
        }
    }

    void Light()
    {
        Debug.Log("スキル攻撃 解放");
        GameObject skill = null;
        if (weaponLife.weapon == 0)
            skill = Instantiate(data.FindWithID(getID.main).LightSkilObj, transform.position, Quaternion.identity);
        else
            skill = Instantiate(data.FindWithID(getID.sub).LightSkilObj, transform.position, Quaternion.identity);

        skill.transform.localScale = transform.localScale;
        Vector3 scal = Vector3.one;
        scal.x = transform.localScale.x;
        skill.transform.localScale = scal;
    }

    void Heavy()
    {
        Debug.Log("スキル攻撃 崩壊");
        GameObject skill = null;

        if (weaponLife.weapon == 0)
            skill = Instantiate(data.FindWithID(getID.main).HeavySkilObj, transform.position, Quaternion.identity);
        else
            skill = Instantiate(data.FindWithID(getID.sub).HeavySkilObj, transform.position, Quaternion.identity);

        skill.transform.localScale = transform.localScale;
        Vector3 scal = Vector3.one;
        scal.x = transform.localScale.x;
        skill.transform.localScale = scal;
    }
}