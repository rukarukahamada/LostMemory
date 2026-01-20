using UnityEngine;
using UnityEngine.UI;

public class AddWeapon : MonoBehaviour
{
    [Header("‰ğ•ú‚µ‚½‚¢•Ší‚Ì"),SerializeField] int no;
    W_StatusDataStore data;
    W_StatusData weaponData;
    Transform setWeaponList;
    Transform setItemList;
    GameObject weaponOption;
    GameObject inventoryOption;
    string name;

    GameObject Image;
    Text weaponName;

    private void Start()
    {
        data = GameObject.Find("player ex").GetComponent<W_StatusDataStore>();

        GameObject parent = GameObject.Find("Canvas");
        setWeaponList = parent.transform.Find("menuCanvas/menuScreen/menu_Gear/WeaponList/Scroll View/Viewport/Content-Weapon");
        setItemList = parent.transform.Find("menuCanvas/menuScreen/menu_Inventory/Scroll View/Viewport/Content");
        if (setItemList == null) Debug.Log(" Canvas ‚ª“ñ‚ÂˆÈã‘¶İ‚µ‚Ä‚¢‚é‰Â”\«‚ª‚ ‚è‚Ü‚·");

        weaponData = data.FindWithID(no);
        if (weaponData == null) Debug.Log("‚»‚ñ‚È•Ší‚Í‘¶İ‚µ‚È‚¢‚í");
        weaponOption = weaponData.GearList;
        name = weaponData.Name;
        inventoryOption = weaponData.MenuList;

        var camera = GameObject.Find("SubCamera").gameObject;
        Image = camera.transform.Find("SubCanvas/Image").gameObject;
        weaponName = Image.transform.Find("Text").GetComponent<Text>();
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"weaponOption: {weaponOption}");
        Debug.Log($"setWeaponList: {setWeaponList}");
        Debug.Log($"inventoryOption: {inventoryOption}");
        Debug.Log($"setItemList: {setItemList}");
        Debug.Log($"Image: {Image}");
        Debug.Log($"weaponName: {weaponName}");
        if (other.gameObject.CompareTag("Player"))
        {
            Instantiate(weaponOption, Vector3.zero, Quaternion.identity, setWeaponList);
            Instantiate(inventoryOption, Vector3.zero, Quaternion.identity, setItemList);

            Image.SetActive(true);
            weaponName.text = name + " ‚ğ“üè";
            Destroy(gameObject);
        }
    }
}
