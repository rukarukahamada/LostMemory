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
    //public SpownPos SpownPos;
    public CameraManager CameraManager;
    public Transform lastRestArea;

    [SerializeField, Header("�v���C���[������")]
    public Transform target;

    public menu_Manager menuManager;

    [Header("���苗��")]
    public float range = 3f;
    [Header("�t�F�[�h�C�����鎞��")]
    public float fadespeed = 1.0f;
    [Header("�t�F�[�h�C���A�A�E�g�p�̃C���[�W������")]
    public Image FadeImage;
    [Header("RestWindow������")]
    public GameObject WindowImage;
    [Header("FastTravel_Menu������")]
    public GameObject FastTravelImage;
    [Header("FastTravel_Window������")]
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
        rest = input.actions["restArea_intaract"];     //�x�e���ɐG��鎞�̃A�N�V����
        cancel = input.actions["restArea_cancel"];     //�x�e���̃Y�[���A�E�g���̃A�N�V����
        select = input.actions["restArea_select"];     //�x�e���̃E�B���h�E�I���A�N�V����
        decision = input.actions["resrArea_decision"]; //�x�e���̌���{�^��
        ft_select = input.actions["FastTravel_select"];//�x�e���̃t�@�X�g�g���x����ʑI���A�N�V����        
        PlayerInput.SwitchCurrentActionMap("Player");
        Debug.Log("�A�N�V�����}�b�v�� 'Player' �ɐ؂�ւ��܂����B");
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
        CameraManager.RestAreaZoom();
        Invoke("Fade", 0.15f);
    }
    private void Fade() //�t�F�[�h�C��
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

        if (RestCheack == true)//�Y�[���A�E�g���̏���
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
                Debug.Log("�A�N�V�����}�b�v�� 'Player' �ɐ؂�ւ��܂����B");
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
                    CameraManager.target = lastRestArea.transform;
                    CameraManager.RestAreaZoomOut();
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
        Debug.Log("�A�N�V�����}�b�v�� 'Player' �ɐ؂�ւ��܂����B");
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
            //SpownPos.RespownEnemy();
            //������v���C���[�ɕύX������
            PlayerInput.SwitchCurrentActionMap("RestArea");
            CameraManager.target = nearestArea.transform;
            RestCheack = true;
            if (nearestArea != null)
            {
                CameraManager.target = nearestArea.transform;
                PlayerControler.hp = PlayerHPManager.MAXHP;
                PlayerHPManager.player_HP.player_HP_slider.value = PlayerHPManager.MAXHP;
                StartCoroutine(FadeOut()); //�t�F�[�h�A�E�g�̏����J�n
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
