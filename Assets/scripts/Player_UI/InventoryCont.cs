using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.VirtualTexturing;

public class InventoryCont : MonoBehaviour
{
    EventSystem system;
    InputAction up;
    InputAction dw;
    GameObject[] InList;
    [SerializeField] int itemListNo = 0;
    PlayerInput input;
    bool top;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        system = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        input = GameObject.Find("player ex").GetComponent<PlayerInput>();
        InputActionMap UIMap = input.actions.FindActionMap("UI");
        if (input == null)
            Debug.Log("Playerの名前が変更されています、用修正");

        up = UIMap.FindAction("Up");
        dw = UIMap.FindAction("Down");

        int count = transform.childCount;
        InList = new GameObject[count];
        for (int i = 0; i < count; i++)
            InList[i] = transform.GetChild(i).gameObject;
    }
    private void OnEnable()
    {
        for(int i = 0;i < InList.Length; i++)
        {
            if (InList[i].activeSelf)
            {
                system.firstSelectedGameObject = InList[i];
                itemListNo = i;
                break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (up.WasPressedThisFrame())
        {
            itemListNo--;
            top = true;
        }
        if (dw.WasPressedThisFrame())
        {
            itemListNo++;
            top = false;
        }

        if (itemListNo == InList.Length)
            itemListNo = 0;
        if (itemListNo == -1)
            itemListNo = InList.Length - 1;

        if (!InList[itemListNo].activeSelf)
        {
            if (top)
                itemListNo--;
            else 
                itemListNo++;
        }

    }
}
