using System.Collections;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;

public class restArea : MonoBehaviour
{
    public PlayerControler PlayerControler;
    public Player_HP_Manager PlayerHPManager;
    public FastTravelMenu FastTravelMenu;
    public FastTravelWindow FastTravelWindow;
    public SpownPos SpownPos;
    public CameraManager CameraManager;
    public Transform lastRestArea;

    [SerializeField, Header("プレイヤーを入れる")]
    public Transform target;

    public menu_Manager menuManager;

    [Header("判定距離")]
    public float range = 3f;
    [Header("フェードインする時間")]
    public float fadespeed = 1.0f;
    [Header("フェードイン、アウト用のイメージを入れる")]
    public Image FadeImage;
    [Header("RestWindowを入れる")]
    public GameObject WindowImage;
    [Header("FastTravel_Menuを入れる")]
    public GameObject FastTravelImage;
    [Header("FastTravel_Windowを入れる")]
    public GameObject FastTravelWindowImage;

    public bool triggerd = false; //In Out判定
    public Text text;
    public bool RestCheack; //触れたかどうか
    [SerializeField]
    public bool WindowCheck;
    public bool Menu_window;

    public PlayerInput PlayerInput;
    public InputAction decision;
    private InputAction select;
    private InputAction cancel; 
    private InputAction rest;
    private InputAction ft_select;

    [SerializeField]
    private int st;

    [SerializeField]
    public GameObject nearestArea;

    void Start()
    {
        startTime();
    }
    private async Task startTime()
    {
        await UniTask.Yield(PlayerLoopTiming.Update);
        text.enabled = false;
        var input = GetComponent<PlayerInput>();

        RestCheack = false;
        WindowCheck = false;
        rest = input.actions["restArea_intaract"];     //休憩所に触れる時のアクション
        cancel = input.actions["restArea_cancel"];     //休憩所のズームアウト時のアクション
        select = input.actions["restArea_select"];     //休憩所のウィンドウ選択アクション
        decision = input.actions["resrArea_decision"]; //休憩所の決定ボタン
        ft_select = input.actions["FastTravel_select"];//休憩所のファストトラベル画面選択アクション        
        PlayerInput.SwitchCurrentActionMap("Player");
        Debug.Log("アクションマップを 'Player' に切り替えました。");
    }
    public IEnumerator FadeOut() //フェードアウト処理
    {
        float time = 0f;
        Color color = FadeImage.color;
        while (time < fadespeed)
        {
            time += Time.deltaTime;
            color.a = time / fadespeed; //a = 透明度
            FadeImage.color = color;
            yield return null;
        }
        FastTravelImage.SetActive(true);
        color.a = 1f; //不透明
        FadeImage.color = color;
    }
    public IEnumerator FadeIn() //フェードイン処理
    {
        float time = 0f;
        Color color = FadeImage.color;
        while (time < fadespeed)
        {
            time += Time.deltaTime;
            color.a = 1f - time / fadespeed; //a = 透明度
            FadeImage.color = color;
            yield return null;
        }
        color.a = 0f; //不透明
        FadeImage.color = color;


    }

    private void CameraZoom() //ズーム処理呼び出し
    {
        CameraManager.RestAreaZoom();
        Invoke("Fade", 0.15f);
    }
    private void Fade() //フェードイン
    {
        StartCoroutine(FadeIn());
        text.enabled = true;
        cancel.Enable();
    }
    void Update()
    {
        if(!RestCheack)
        {
            nearestArea = FindNearestRestArea();
        }

        //if (PlayerInput.currentActionMap.name != ("RestArea")) return;

        float distance = Vector3.Distance(nearestArea.transform.position, target.position);
        if (distance <= range && !triggerd)
        {
            triggerd = true;

        }
        else if (distance > range && triggerd)
        {
            triggerd = false;
        }

        if (RestCheack == true)　//ズームアウト時の処理
        {
            ft_select.Enable();
            decision.Enable();
            if(Menu_window == false)
            {
                switch (FastTravelMenu.ct)
                {
                    case 0:
                        if (decision.WasPressedThisFrame())
                        {
                            Debug.Log("tOk");
                            FastTravelWindowImage.SetActive(true);
                            FastTravelImage.SetActive(false);
                            Invoke("MenuWindowChecktrue", 0.1f);
                        }
                        break;
                    case 1:
                        if (decision.WasPressedThisFrame())
                        {
                            Debug.Log("dOk");
                        }
                        break;

                }
            }
            if (Menu_window == true)
            {
                switch (FastTravelWindow.ct)
                {
                    case 0:
                        if (decision.WasPressedThisFrame())
                        {
                            Debug.Log("0Ok");
                            Warp();

                        }
                        break;
                    case 1:
                        if (decision.WasPressedThisFrame())
                        {
                            Debug.Log("1Ok");
                            Warp();
                        }
                        break;
                    case 2:
                        if (decision.WasPressedThisFrame())
                        {
                            Debug.Log("2Ok");
                            Warp();
                        }
                        break;
                    case 3:
                        if (decision.WasPressedThisFrame())
                        {
                            Debug.Log("3Ok");
                            Warp();
                        }
                        break;

                }
                if(cancel.WasPressedThisFrame())
                {
                    FastTravelWindowImage.SetActive(false);
                    FastTravelImage.SetActive(true);
                    Invoke("MenuWindowCheckfalse", 0.1f);
                }
            }

            if (cancel.WasPressedThisFrame()& Menu_window == false) //Esc
            {
                PlayerInput.SwitchCurrentActionMap("Player");
                menuManager.Off();
                Debug.Log("アクションマップを 'Player' に切り替えました。");
                RestCheack = false;
                text.enabled = false;
                CameraManager.RestAreaZoomOut();
                lastRestArea = nearestArea.transform;
                WindowImage.SetActive(false);
                WindowCheck = false;
                Menu_window = false;
                FastTravelImage.SetActive(false);
            }
            else if (ft_select.WasPressedThisFrame())
            {
                var Select = ft_select.ReadValue<Vector2>();
                if (Select.y == 1)
                {
                    FastTravelMenu.OnUp();
                }
                else if (Select.y == -1)
                {
                    FastTravelMenu.OnDown();
                }
            }
            if (ft_select.WasPressedThisFrame())
            {
                var Select = ft_select.ReadValue<Vector2>();
                if (Select.y == 1)
                {
                    FastTravelWindow.OnUp();
                }
                else if (Select.y == -1)
                {
                    FastTravelWindow.OnDown();
                }
            }
        }
        if(WindowCheck==true)
        {
            select.Enable();
            decision.Enable();
            switch (WindowCheck)
            {
                case true:
                    if (select.WasPressedThisFrame()) //選択処理
                    {
                        var Select = select.ReadValue<Vector2>();
                        if (Select.x == 1)
                        {
                            RestWindowManager.RestWindowInstance.OnRight();
                            st = 1; 
                        }
                        else if (Select.x == -1)
                        {
                            RestWindowManager.RestWindowInstance.OnLeft();
                            st = 2;
                        }
                    }
                    break;
            }

            if (st == 1 && decision.WasPressedThisFrame())
            {
                WindowImage.SetActive(false);
                WindowCheck = false;
                select.Disable();
                decision.Disable();
                menuManager.decisionAction.Enable();
            }
            else if (st == 2 && decision.WasPressedThisFrame())
            {
                if(lastRestArea != null)
                {
                    var offset = new Vector3(-3f, -0.2f, 0f);
                    rest.Enable();
                    text.enabled = false;
                    WindowCheck = false;
                    RestCheack = false;
                    target.position = offset + lastRestArea.transform.position;
                    CameraManager.target = lastRestArea.transform;
                    CameraManager.RestAreaZoomOut();
                    WindowImage.SetActive(false);
                    Debug.Log("アクションマップを 'Player' に切り替えました。");
                    PlayerInput.SwitchCurrentActionMap("Player");
                    select.Disable();
                    decision.Disable();
                    menuManager.Off();
                    menuManager.decisionAction.Enable();
                }
                else
                {
                    Debug.LogWarning("最後に触れた休憩所がありません");
                }
                
            }
        }
    }
    public void Warp()
    {
        FastTravelWindowImage.SetActive(false);
        FastTravelImage.SetActive(false);
        Menu_window = false;
        var offset = new Vector3(-3f, -0.2f, 0f);
        target.position = offset + FastTravelWindow.warp[FastTravelWindow.ct].transform.position;
        rest.Enable();
        text.enabled = false;
        WindowCheck = false;
        RestCheack = false;
        CameraManager.target = FastTravelWindow.warp[FastTravelWindow.ct].transform;
        CameraManager.RestAreaZoomOut();
        WindowImage.SetActive(false);
        Debug.Log("アクションマップを 'Player' に切り替えました。");
        PlayerInput.SwitchCurrentActionMap("Player");
        select.Disable();
        decision.Disable();
        menuManager.Off();
        menuManager.decisionAction.Enable();
    }
    public void MenuWindowCheckfalse()
    {
        Menu_window = false;
    }
    public void MenuWindowChecktrue()
    {
        Menu_window = true;
    }
    public void Onbutton()
    {
        {
            SpownPos.RespownEnemy();
            //操作をプレイヤーに変更したい
            PlayerInput.SwitchCurrentActionMap("RestArea");
            CameraManager.target = nearestArea.transform;
            RestCheack = true;
            if (nearestArea != null)
            {
                CameraManager.target = nearestArea.transform;
                PlayerControler.hp = PlayerHPManager.MAXHP;
                PlayerHPManager.player_HP.player_HP_slider.value = PlayerHPManager.MAXHP;
                StartCoroutine(FadeOut()); //フェードアウトの処理開始
                Invoke("CameraZoom", 0.25f);
            }
        }
    }
    public void UIdecision()
    {
        menuManager.decisionAction.Disable();
    }
    private GameObject FindNearestRestArea()
    {
        GameObject[] restAreas = GameObject.FindGameObjectsWithTag("RestArea");
        GameObject nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject restArea in restAreas)
        {
            float distance = Vector3.Distance(transform.position, restArea.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = restArea;
            }
        }

        return nearest;
    }
}
