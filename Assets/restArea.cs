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
    public CameraManager CameraManager;
    public Transform lastRestArea;

    [SerializeField, Header("プレイヤーを入れる")]
    public Transform target;

    


    [Header("判定距離")]
    public float range = 3f;
    [Header("フェードインする時間")]
    public float fadespeed = 1.0f;
    [Header("フェードイン、アウト用のイメージを入れる")]
    public Image FadeImage;
    [Header("RestWindowを入れる")]
    public GameObject WindowImage;

    
    


    public bool triggerd = false; //In Out判定
    public TextMeshProUGUI check;
    public Text text;
    public bool RestCheack; //触れたかどうか
    [SerializeField]
    private bool WindowCheck;

    public PlayerInput PlayerInput;
    private InputAction decision;
    private InputAction select;
    private InputAction cancel; 
    private InputAction rest;
    private InputAction tab;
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
        tab = input.actions["restArea_window"];        //休憩所のWindow表示ボタン
        decision = input.actions["resrArea_decision"]; //休憩所の決定ボタン
        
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
        //float MoveValueX = select.ReadValue<Vector2>().x;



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
        if (triggerd == true && RestCheack == false) //ズームイン時の処理
        {
            check.enabled = true;
        }
        
        if (RestCheack == true)　//ズームアウト時の処理
        {
            if (cancel.WasPressedThisFrame()) //Esc
            {
                PlayerInput.SwitchCurrentActionMap("Player");
                Debug.Log("アクションマップを 'Player' に切り替えました。");
                RestCheack = false;
                text.enabled = false;
                CameraManager.RestAreaZoomOut();
                lastRestArea = nearestArea.transform;
                WindowImage.SetActive(false);
                WindowCheck = false;
            }
            if (tab.WasPressedThisFrame()) //休憩所の画面表示処理
            {
                
                WindowImage.SetActive(true);
                WindowCheck = true;
            }
            //switch (WindowCheck)
            //{
            //    case true:
            //        if(select.WasPressedThisFrame()) //選択処理
            //        {
            //            switch ()
            //            {
            //                case 1: //No
            //                    RestWindowManager.RestWindowInstance.OnRight();
            //                    st = 1;
            //                    break;

            //                case -1: //Yes
            //                    RestWindowManager.RestWindowInstance.OnLeft();
            //                    st = 2;
            //                    break;
            //            }
            //        }
            //        break;
            //}

            if (st == 1 && decision.WasPressedThisFrame()) 
            {
                
                WindowImage.SetActive(false);
            }
            if (st == 2 && decision.WasPressedThisFrame())
            {
                st = 0;
                var offset = new Vector3(-3, 0, 0);
                
                rest.Enable();
                text.enabled = false;
                WindowCheck = false;
                RestCheack = false;
                target.position = offset + lastRestArea.transform.position;
                CameraManager.target = lastRestArea.transform;
                CameraManager.RestAreaZoomOut();
                WindowImage.SetActive(false);
            }
        }
        

        else if (triggerd == false) //休憩所に触れられるかどうかのマーク
        {
            check.enabled = false;
        }
    }
    public void Onbutton()
    {
        Debug.Log("oseteru");
        
        {
            //操作をプレイヤーに変更したい
            Debug.Log("Q");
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
