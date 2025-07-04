using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class restArea : MonoBehaviour
{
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

    private bool triggerd = false; //In Out判定
    public TextMeshProUGUI check;
    public Text text;
    [SerializeField]
    private bool RestCheack; //触れたかどうか

    private InputAction cancel;
    private InputAction rest;

    void Start()
    {
        text.enabled = false;
        var input = GetComponent<PlayerInput>();
        rest = input.actions["restArea_intaract"]; //休憩所に触れる時のアクション
        cancel = input.actions["restArea_cancel"]; //休憩所のズームアウト時のアクション
        RestCheack = false;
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
            color.a = 1f-time / fadespeed; //a = 透明度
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
    }
    void Update()
    {
        float distance = Vector3.Distance(transform.position,target.position);
        if(distance<=range&&!triggerd)
        {
            triggerd = true;
            Debug.Log("in");   
            
        }
        else if (distance > range && triggerd)
        {
            triggerd = false;
            Debug.Log("out");
        }
        if (triggerd == true&&RestCheack==false) //ズームイン時の処理
        {
            check.enabled = true;
            if (rest.WasPressedThisFrame())　
            {
                Debug.Log("Q");
                RestCheack = true;
                PlayerControler.hp = PlayerHPManager.MAXHP;
                PlayerHPManager.player_HP.player_HP_slider.value = PlayerHPManager.MAXHP;
                StartCoroutine(FadeOut()); //フェードアウトの処理開始
                Invoke("CameraZoom",0.25f);
                //CameraManager.RestAreaZoom();
            }
        }
        
        if (RestCheack == true)　//ズームアウト時の処理
        { 
            if(cancel.WasPressedThisFrame())
            {
                RestCheack = false;
                text.enabled=false;
                CameraManager.RestAreaZoomOut();
            }
        }
        
        else if (triggerd == false) //休憩所に触れられるかどうかのマーク
        {
            check.enabled = false;
        }
    }
}
