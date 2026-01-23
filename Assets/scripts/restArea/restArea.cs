using System.Collections;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
//using UnityEditor.PackageManager.UI;ビルド時エラーのため

public class restArea : MonoBehaviour
{
    public List<Transform> spawnpos = new List<Transform>();    
    public Enemy_HP_Manager Enemy_hp_Manager;
    public EnemyRespawn EnemyRespawn;
    public PlayerControler PlayerControler;
    public Player_HP_Manager PlayerHPManager;
    public FastTravelMenu FastTravelMenu;
    public FastTravelWindow fastTravelWindow;
    //public SpownPos SpownPos;
    public CameraManager cameraManager;
    public Transform lastRestArea;

    [SerializeField, Header("プレイヤーのターゲット")]
    public Transform target;

    public menu_Manager menuManager;

    [Header("接触範囲")]
    public float range = 3f;
    [Header("フェードインに要する時間")]
    public float fadespeed = 1.0f;
    [Header("フェードイン・アウト用のイメージ")]
    public Image FadeImage;
    [Header("RestWindow表示")]
    public GameObject WindowImage;
    [Header("FastTravel_Menu表示")]
    public GameObject FastTravelImage;
    [Header("FastTravel_Window表示")]
    public GameObject FastTravelWindowImage;
    
    public bool triggerd = false; //In Out����
    public Text text;
    public bool RestCheack; //�G�ꂽ���ǂ���
    [SerializeField]
    public bool WindowCheck;
    public bool Menu_window;

    public PlayerInput PlayerInput;
    public InputAction decision;
    private InputAction select;
    private InputAction cancel; 
    private InputAction rest;
    private InputAction ft_select;
    private InputAction re_menu;

    [SerializeField]
    private int st;

    [SerializeField]
    public GameObject nearestArea;
    bool opeMenu = false;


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
        rest = input.actions["restArea_intaract"];     //�x�e���ɐG��鎞�̃A�N�V����
        cancel = input.actions["restArea_cancel"];     //�x�e���̃Y�[���A�E�g���̃A�N�V����
        select = input.actions["restArea_select"];     //�x�e���̃E�B���h�E�I���A�N�V����
        decision = input.actions["resrArea_decision"]; //�x�e���̌���{�^��
        ft_select = input.actions["FastTravel_select"];
        re_menu = input.actions["restArea_Menu"];
        PlayerInput.SwitchCurrentActionMap("Player");
        Debug.Log("アクションマップ'Player' に切り替わりました");
    }
    public IEnumerator FadeOut() //�t�F�[�h�A�E�g����
    {
        float time = 0f;
        Color color = FadeImage.color;
        while (time < fadespeed)
        {
            time += Time.deltaTime;
            color.a = time / fadespeed; //a = �����x
            FadeImage.color = color;
            yield return null;
        }
        FastTravelImage.SetActive(true);
        color.a = 1f; //�s����
        FadeImage.color = color;
        RestCheack = true;
    }
    public IEnumerator FadeIn() //�t�F�[�h�C������
    {
        float time = 0f;
        Color color = FadeImage.color;
        while (time < fadespeed)
        {
            time += Time.deltaTime;
            color.a = 1f - time / fadespeed; //a = �����x
            FadeImage.color = color;
            yield return null;
        }
        color.a = 0f; //�s����
        FadeImage.color = color;
    }

   


    private void CameraZoom() //�Y�[�������Ăяo��
    {
        cameraManager.RestAreaZoom();
        Invoke("Fade", 0.15f);
    }
    private void Fade() //�t�F�[�h�C��
    {
        StartCoroutine(FadeIn());
        text.enabled = true;
    }
    void Update()
    {
        //検知
        if(!RestCheack)
        {
            nearestArea = FindNearestRestArea();
        }

        float distance = Vector3.Distance(nearestArea.transform.position, target.position);
        if (distance <= range && !triggerd)
        {
            triggerd = true;

        }
        else if (distance > range && triggerd)
        {
            triggerd = false;
        }

        if (RestCheack == true)//�Y�[���A�E�g���̏���
        {

            ft_select.Enable();
            decision.Enable();
            re_menu.Enable();

            if (re_menu.WasPressedThisFrame())
            {
                PlayerInput.SwitchCurrentActionMap("UI");
            }

            if (PlayerInput.currentActionMap.name == ("UI")) return;

            if (Menu_window == false)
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
                            PlayerInput.SwitchCurrentActionMap("UI");
                        }
                        break;
                }
            }
            if (Menu_window == true)
            {
                switch (fastTravelWindow.ct)
                {
                    case 0:
                        if (decision.WasPressedThisFrame())
                        {
                            Warp();
                        }
                        break;
                    case 1:
                        if (decision.WasPressedThisFrame())
                        {
                            Warp();
                        }
                        break;
                    case 2:
                        if (decision.WasPressedThisFrame())
                        {
                            Warp();
                        }
                        break;
                    case 3:
                        if (decision.WasPressedThisFrame())
                        {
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

            //ウインドウキャンセル&敵生成
            if (cancel.WasPressedThisFrame()& Menu_window == false) //Esc
            {
                //----------------------------------------------
                var obj = GameObject.FindWithTag("Spawn");
                SpawnPoint spawnPoint = obj.GetComponent<SpawnPoint>();
                spawnPoint.Spawn();

                PlayerInput.SwitchCurrentActionMap("Player");
                menuManager.Off();
                RestCheack = false;
                text.enabled = false;
                cameraManager.RestAreaZoomOut();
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
                    fastTravelWindow.OnUp();
                }
                else if (Select.y == -1)
                {
                    fastTravelWindow.OnDown();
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
                    if (select.WasPressedThisFrame()) //�I������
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
                    //cameraManager.target = lastRestArea.transform;
                    cameraManager.RestAreaZoomOut();
                    WindowImage.SetActive(false);
                    Debug.Log("�A�N�V�����}�b�v�� 'Player' �ɐ؂�ւ��܂����B");
                    PlayerInput.SwitchCurrentActionMap("Player");
                    select.Disable();
                    decision.Disable();
                    menuManager.Off();
                    menuManager.decisionAction.Enable();
                }
                else
                {
                    Debug.LogWarning("�Ō�ɐG�ꂽ�x�e��������܂���");
                    menuManager.returnMenu.SetActive(false);
                    PlayerInput.SwitchCurrentActionMap("Player");
                    WindowCheck = false;
                    RestCheack = false;
                }
                
            }
        }
    }
    public void Warp()
    {

        if (fastTravelWindow == null || fastTravelWindow.availableIndices.Count == 0 || fastTravelWindow.ct < 0)
        {
            Debug.LogWarning("ワープポイントが選択されていません、または利用可能なポイントがありません。");
            return;
        }
        int selectedWarpIndex = fastTravelWindow.availableIndices[fastTravelWindow.ct];
        GameObject selectedWarpPoint = fastTravelWindow.warp[selectedWarpIndex];
        FastTravelWindowImage.SetActive(false);
        FastTravelImage.SetActive(false);
        Menu_window = false;
        var offset = new Vector3(-3f, -0.2f, 0f);
        target.position = offset + selectedWarpPoint.transform.position;
        //target.position = offset + fastTravelWindow.chack[fastTravelWindow.ct].transform.position;
        rest.Enable();

        StartCoroutine(cameraW());
        text.enabled = false;
        WindowCheck = false;
        RestCheack = false;
        cameraManager.target = selectedWarpPoint.transform;
        cameraManager.RestAreaZoomOut();
        WindowImage.SetActive(false);
        Debug.Log("アクションマップを 'Player' に切り替えます");
        PlayerInput.SwitchCurrentActionMap("Player");
        select.Disable();
        decision.Disable();
        menuManager.Off();
        menuManager.decisionAction.Enable();
    }

    private IEnumerator cameraW()
    {
        yield return new WaitForSeconds(0.5f);

        cameraManager.CameraWarp();
    }
    public void MenuWindowCheckfalse()
    {
        Menu_window = false;
    }
    public void MenuWindowChecktrue()
    {
        Menu_window = true;
    }

    //レストエリアに接触
    public void Onbutton()
    {
        {
            //敵を消す所
            GameObject[] enemy = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject obj in enemy)
            {
                // その敵が HP マネージャーを持っていれば取得して実行
                if (obj.TryGetComponent<Enemy_HP_Manager>(out var hpManager))
                {
                    hpManager.HPdestroy();
                }
                Destroy(obj);
            }

            PlayerInput.SwitchCurrentActionMap("RestArea");Debug.Log("resutooseteru");
            cameraManager.target = nearestArea.transform;
            if (nearestArea != null)
            {
                cameraManager.target = nearestArea.transform;
                PlayerControler.hp = PlayerHPManager.MAXHP;
                PlayerControler.ResetHealCount(); // Playerの回復回数リセット
                PlayerHPManager.player_HP.player_HP_slider.value = PlayerHPManager.MAXHP; 
                StartCoroutine(FadeOut());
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
