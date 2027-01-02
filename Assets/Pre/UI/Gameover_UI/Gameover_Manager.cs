using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Gameover_Manager : MonoBehaviour
{
    [Header("Gameover_sentenceを入れる")]
    public Gameover_sentence gameover_Sentence;
    [Header("PlayerControlerを入れる")]
    public PlayerController playerController;
    [Header("restAreaを入れる")]
    public restArea restArea;
    [Header("CameraManagerを入れる")]
    public CameraManager cameraManager;
    [Header("PlayerHPManagerを入れる")]
    public Player_HP_Manager player_HP_Manager;
    [Header("フェードインする時間")]
    public float fadespeed = 2.0f;
    [Header("フェードインするまでの遅延")]
    public float fade_delay;
    [Header("背景の透過度 0～1.0")]
    public float Transparency;

    public BossSpawn bossSpawn;
    
    public Vector3 offset;

    private bool gameover = false; //繰り返しを止める
    public Image image;            //黒背景

    WeaponLife weaponLife;

    private void Start()
    {
        offset = new Vector3(-3, 0, 0);
        gameover_Sentence.fadespeed = fadespeed;
        gameover_Sentence.fade_delay = fade_delay;
        gameover_Sentence.Transparency = Transparency;
        weaponLife=GameObject.Find("player ex").GetComponent<WeaponLife>();
    }

    private void Update()
    {
        if (playerController.hp <= 0&&gameover==false)
        {
            StartCoroutine(FadeinImage());
            gameover_Sentence.StartCoroutine(gameover_Sentence.FadeinSentence());
            gameover = true;
            weaponLife.nowLife[0] = 0;
            weaponLife.nowLife[1] = 0;
        }
    }

    private IEnumerator FadeinImage()
    {
        yield return new WaitForSeconds(fade_delay);
        Color color = image.color;
        color.a = 0;

        image.color = color;

        while(color.a< Transparency)
        {
            color.a += Time.deltaTime / fadespeed;
            image.color = color;
            yield return null;
        }
        color.a = Transparency;
        image.color = color;
        Invoke("GameoverBack", 1.5f);
    }
    private void GameoverBack()
    {
        restArea.target.transform.position = offset + cameraManager.target.transform.position;
        playerController.hp = player_HP_Manager.MAXHP;
        playerController.ResetHealCount();
        bossSpawn.ResetBoss();
        player_HP_Manager.player_HP.player_HP_slider.value = player_HP_Manager.MAXHP;

        // プレイヤーの移動先に合わせて、同じタイミングでカメラを切り替える
        cameraManager.CameraWarp();

        gameover_Sentence.GameoverSet();

        Color color = image.color;
        color.a = 0;
        image.color = color;

        gameover = false;
    }
}