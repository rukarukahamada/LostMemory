using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Windows;
using UnityEngine.SceneManagement;
using System.Collections;

public class menu_Manager : MonoBehaviour
{
    [SerializeField,Header("Canvas")] Canvas canvas;
    [SerializeField,Header("menuScreenを入れる")]
    private GameObject menuScreen;
    [SerializeField, Header("menuSelectを入れる")]
    private GameObject menuSelect;
    [SerializeField, Header("menu_Gearを入れる")]
    private GameObject gearMenu;
    [SerializeField, Header("menu_Inventoryを入れる")]
    private GameObject inventoryMenu;
    [SerializeField, Header("RestWindowを入れる")]
    public GameObject returnMenu;
    [SerializeField, Header("BGMOptionを入れる")]
    private GameObject optionMenu;
    [SerializeField, Header("Gearを入れる")] 
    private GameObject gear;
    [SerializeField, Header("Inventoryを入れる")] 
    private GameObject inventory;
    [SerializeField, Header("Returnを入れる")] 
    private GameObject Return;
    [SerializeField, Header("Optionを入れる")]
    private GameObject option;

    [SerializeField, Header("restAreaコンポーネントを入れる")]
    private restArea restArea_;

    int menuCount = 0;
    [SerializeField]
    bool isMenuActive = false;
    bool isSelectActive = false;

    PlayerInput playerInput;

    InputAction menuAction;
    public InputAction decisionAction;
    InputAction backAction;
    InputAction rightAction;
    InputAction leftAction;

    public AudioClip select;

    public AudioClip change;

    public AudioClip cancel;

    AudioSource audioSource;

    private void Awake()
    {
        GameObject par = GameObject.Find("Canvas").gameObject;
        if (canvas == null) canvas = par.GetComponent<Canvas>();
        if (menuAction == null) menuScreen = par.transform.Find("menuCanvas/menuScreen").gameObject;
        if (menuSelect == null) menuSelect = menuScreen.transform.Find("menuSelect").gameObject;
        if(gearMenu == null) gearMenu = menuScreen.transform.Find("menu_Gear").gameObject;
        if(inventoryMenu == null) inventoryMenu = menuScreen.transform.Find("menu_Inventory").gameObject;
        if (returnMenu == null) returnMenu = menuScreen.transform.Find("RestWindow").gameObject;
        if (optionMenu == null) optionMenu = menuScreen.transform.Find("BGMOption").gameObject;
        if (gear == null) gear = menuScreen.transform.Find("Gear").gameObject;
        if (inventory == null) inventory = menuScreen.transform.Find("Inventory").gameObject;
        if (Return == null) Return = menuScreen.transform.Find("Return").gameObject;
        if (option == null) option = menuScreen.transform.Find("Option").gameObject;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        InputActionMap UIMap = playerInput.actions.FindActionMap("UI");
        menuScreen.SetActive(false);


        audioSource = GetComponent<AudioSource>();

        menuAction = UIMap.FindAction("Menu");
        decisionAction = UIMap.FindAction("Decision");
        backAction = UIMap.FindAction("Back");
        rightAction = UIMap.FindAction("Right");
        leftAction = UIMap.FindAction("Left");
        gearMenu.SetActive(false);
        inventoryMenu.SetActive(false);
        returnMenu.SetActive(false);
        optionMenu.SetActive(false);

        menuCount = 0;
        /*
        playerInput.SwitchCurrentActionMap("RestArea");
        Debug.Log("アクションマップを 'RestArea' に切り替えました。");*/
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInput.currentActionMap.name != ("UI"))
        {
            canvas.sortingOrder = 0;
            menuScreen.SetActive(false);
            isMenuActive=false;
            return;
        }
        canvas.sortingOrder = 10;

        /*if (audioSource == null) { Debug.Log("オーディションなし"); }

        if (select == null) { Debug.Log("SEなし"); }*/





        StartCoroutine(Wait());
        //if (restArea.RestCheack == false)
        //{

        //}
        if (menuAction.WasPressedThisFrame()&&isMenuActive==true) 
        {
            /*isMenuActive = !isMenuActive;
            menuScreen.SetActive(isMenuActive);
            gearMenu.SetActive(false);
            inventoryMenu.SetActive(false);
            returnMenu.SetActive(false);
            optionMenu.SetActive(false);*/

            //Playerのアクションマップを無効　
            //playerInput.actions.FindActionMap("Player").Disable(); //*失敗。ネームをUIに変えると無効化できる。

            cancelSE();

            gearMenu.SetActive(false);
            inventoryMenu.SetActive(false);
            returnMenu.SetActive(false);
            optionMenu.SetActive(false);
            menuScreen.SetActive(false);
            isMenuActive = false;
            if (!restArea_.RestCheack) 
            {
            playerInput.SwitchCurrentActionMap("Player");
            Debug.Log("アクションマップを 'Player' に切り替えました。");
            }
            else
            {
                playerInput.SwitchCurrentActionMap("RestArea");
                Debug.Log("アクションマップを 'RestArea' に切り替えました。");
            }

                Debug.Log("MENU:false");
            menuCount = 0;
        }

        if (isSelectActive)
        {
            if (backAction.WasPressedThisFrame())
            {
                cancelSE();
                optionMenu.SetActive(false);
                returnMenu.SetActive(false);
                inventoryMenu.SetActive(false);
                gearMenu.SetActive(false);
                isSelectActive = false;
            }
        }
        else
        {
            if (backAction.WasPressedThisFrame())
            {

                cancelSE();

                gearMenu.SetActive(false);
                inventoryMenu.SetActive(false);
                returnMenu.SetActive(false);
                optionMenu.SetActive(false);
                menuScreen.SetActive(false);
                isMenuActive=false;
                menuCount = 0;
                if (!restArea_.RestCheack)
                {
                    playerInput.SwitchCurrentActionMap("Player");
                    Debug.Log("アクションマップを 'Player' に切り替えました。");
                }
                else
                {
                    playerInput.SwitchCurrentActionMap("RestArea");
                    Debug.Log("アクションマップを 'RestArea' に切り替えました。");
                }

            }
        }



        if (rightAction.WasPressedThisFrame())
        {
            changeSE();
            menuCount++;
            if (menuCount > 3)
            {
                menuCount = 3;
            }
        }
        else if (leftAction.WasPressedThisFrame())
        {
            changeSE();
            menuCount--;
            if (menuCount < 0)
            {
                menuCount = 0;
            }
        }
        switch (menuCount)
        {
            case 0:
                menuSelect.transform.localPosition = gear.transform.localPosition;
                if (decisionAction.WasPressedThisFrame())
                {
                    selectSE();
                    gearMenu.SetActive(true);
                    inventoryMenu.SetActive(false);
                    returnMenu.SetActive(false);
                    optionMenu.SetActive(false);
                    isSelectActive = true;
                }/*
                if (backAction.WasPressedThisFrame())
                {
                    cancelSE();
                    gearMenu.SetActive(false);
                    isSelectActive=false;
                }*/
                break;
            case 1:
                menuSelect.transform.localPosition = inventory.transform.localPosition;
                if (decisionAction.WasPressedThisFrame())
                {
                    selectSE();
                    inventoryMenu.SetActive(true);
                    gearMenu.SetActive(false);
                    returnMenu.SetActive(false);
                    optionMenu.SetActive(false);
                    isSelectActive = true;

                }/*
                if (backAction.WasPressedThisFrame())
                {
                    cancelSE();
                    inventoryMenu.SetActive(false);
                    isSelectActive = false;
                }*/
                break;
            case 2:
                menuSelect.transform.localPosition = Return.transform.localPosition;
                if (decisionAction.WasPressedThisFrame() && !restArea_.RestCheack)
                {
                    selectSE();
                    returnMenu.SetActive(true);
                    restArea_.WindowCheck = true;
                    restArea_.UIdecision();
                    gearMenu.SetActive(false);
                    inventoryMenu.SetActive(false);
                    optionMenu.SetActive(false);
                    isSelectActive = true;
                }/*
                if (backAction.WasPressedThisFrame())
                {
                    cancelSE();
                    returnMenu .SetActive(false);
                    isSelectActive = false;
                }*/
                break;
            case 3:
                menuSelect.transform.localPosition = option.transform.localPosition;
                if (decisionAction.WasPressedThisFrame())
                {
                    selectSE();
                    optionMenu.SetActive(true);
                    gearMenu.SetActive(false);
                    returnMenu.SetActive(false);
                    inventoryMenu.SetActive(false);
                    isSelectActive = true;

                
                }/*
                if (backAction.WasPressedThisFrame())
                {
                    cancelSE();
                    optionMenu.SetActive(false);
                    isSelectActive = false;
                }*/
                break;
            default:

                break;
        }
    }

    private IEnumerator Wait()
    {

        

        menuScreen.SetActive(true);
        

        yield return new WaitForSeconds(1f);

        isMenuActive = true;

    }

    void changeSE()
    {
        audioSource.PlayOneShot(change);
    }
    void selectSE()
    {
        audioSource.PlayOneShot(select);
    }
    void cancelSE()
    {
        audioSource.PlayOneShot(cancel);
    }


    public void Off()
    {
        menuScreen.SetActive(false);
        isMenuActive=false;
    }

    public void titleBack(string title)
    {
        //SEManager seManager = SEManager.Instance;
        //seManager.SettingSelectSE();
        SceneManager.LoadScene(title);
    }
}

