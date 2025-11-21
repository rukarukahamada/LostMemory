using UnityEngine;

public class AddWeapon : MonoBehaviour
{
    [Header("‰ğ•ú‚µ‚½‚¢•Ší‚Ì")] public int no;
    [SerializeField] W_StatusDataStore data;
    W_StatusData weaponData;
    GameObject weaponOption;
    Transform setList;

    private void Start()
    {
        //weaponData = data.FindWithID(no);
        setList = transform.Find("/Canvas/menuCanvas/menuScreen/menu_Gear/WeaponList/Scroll View/Viewport/Content-Weapon");
        Debug.Log(setList.name);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Debug.Log("gagaga");
        }
    }
}
