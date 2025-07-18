using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class restArea : MonoBehaviour
{
    private Actions Actions;
    public PlayerControler PlayerControler;
    public Player_HP_Manager PlayerHPManager;
    public CameraManager CameraManager;
    [Header("プレイヤーを入れる")]
    public Transform target;
    [Header("判定距離")]
    public float range = 3f;
    [Header("フェードインする時間")]
    public float fadespeed = 1.0f;
    [Header("フェードイン、アウト用のイメージを入れる")]
    public Image FadeImage;
    [Header("RestWindowを入れる")]
    public GameObject WindowImage;

    private bool triggerd = false; //In Out判定
    public TextMeshProUGUI check;
    public Text text;
    [SerializeField]
    private bool RestCheack; //触れたかどうか
    [SerializeField]
    private bool WindowCheck;

    private InputAction select;
    private InputAction cancel; 
    private InputAction rest;
    private InputAction tab;

    [SerializeField]
    private Transform LastArea;
    private GameObject nearestArea;

    void Awake()
    {
        Actions = new Actions();    
    }
    void Start()
    {
        text.enabled = false;
        var input = GetComponent<PlayerInput>();
        rest = input.actions["restArea_intaract"]; //休憩所に触れる時のアクション
        cancel = input.actions["restArea_cancel"]; //休憩所のズームアウト時のアクション
        select = input.actions["restArea_select"]; //休憩所のウィンドウ選択アクション
        tab = input.actions["restArea_window"];    //休憩所のWindow表示ボタン
        
        RestCheack = false;
        WindowCheck = false;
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
        float MoveValueX = select.ReadValue<Vector2>().x;
        //Debug.Log(("MoveValueX")+MoveValueX);

        if(!RestCheack)
        {
            nearestArea = FindNearestRestArea();
        }

        float distance = Vector3.Distance(transform.position, target.position);
        if (distance <= range && !triggerd)
        {
            triggerd = true;
            Debug.Log("in");

        }
        else if (distance > range && triggerd)
        {
            triggerd = false;
            Debug.Log("out");
        }
        if (triggerd == true && RestCheack == false) //ズームイン時の処理
        {
            check.enabled = true;
            if (rest.WasPressedThisFrame())
            {
                Debug.Log("Q");
                rest.Disable();
                cancel.Disable();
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

        if (RestCheack == true)　//ズームアウト時の処理
        {
            if (cancel.WasPressedThisFrame())
            {
                rest.Enable();
                RestCheack = false;
                text.enabled = false;
                CameraManager.RestAreaZoomOut();
            }
            if (tab.WasPressedThisFrame()) //休憩所の画面表示処理
            {
                WindowImage.SetActive(true);
                WindowCheck = true;
            }
            switch (WindowCheck)
            {
                case true:
                    if(select.WasPressedThisFrame()) //選択処理
                        Actions.Player.Disable();
                    {
                        switch (MoveValueX)
                        {
                            case 1:
                                Debug.Log("right");
                                
                                RestWindowManager.RestWindowInstance.OnRight();
                                break;
                            case -1:
                                Debug.Log("left");
                                RestWindowManager.RestWindowInstance.OnLeft();
                                break;
                        }
                    }
                    break;
                case false:
                    Actions.Player.Enable();
                    break;
            }
        }

        else if (triggerd == false) //休憩所に触れられるかどうかのマーク
        {
            check.enabled = false;
        }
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
