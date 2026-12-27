using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class Gameover_Manager : MonoBehaviour
{
    [Header("Gameover_sentence‚ğ“ü‚ê‚é")]
    public Gameover_sentence gameover_Sentence;
    [Header("PlayerControler‚ğ“ü‚ê‚é")]
    public PlayerController playercontroler;
    [Header("restArea‚ğ“ü‚ê‚é")]
    public restArea restArea;
    [Header("CameraManager‚ğ“ü‚ê‚é")]
    public CameraManager cameraManager;
    [Header("PlayerHPManager‚ğ“ü‚ê‚é")]
    public Player_HP_Manager player_HP_Manager;
    [Header("ƒtƒF[ƒhƒCƒ“‚·‚éŠÔ")]
    public float fadespeed = 2.0f;
    [Header("ƒtƒF[ƒhƒCƒ“‚·‚é‚Ü‚Å‚Ì’x‰„")]
    public float fade_delay;
    [Header("”wŒi‚Ì“§‰ß“x 0`1.0")]
    public float Transparency;

    public BossSpawn bossSpawn;
    



    public Vector3 offset;

    private bool gameover = false; //ŒJ‚è•Ô‚µ‚ğ~‚ß‚é
    public Image image;            //•”wŒi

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
        if (playercontroler.hp <= 0&&gameover==false)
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
        Invoke("GameoverBack", 5f);
    }
    private void GameoverBack()
    {
        Color color = image.color;
        color.a = 0;
        image.color = color;
        gameover = false;
        gameover_Sentence.GameoverSet();
        restArea.target.transform.position = offset + cameraManager.target.transform.position;
        playercontroler.hp = player_HP_Manager.MAXHP;
        playercontroler.ResetHealCount();
        bossSpawn.ResetBoss();
        player_HP_Manager.player_HP.player_HP_slider.value = player_HP_Manager.MAXHP;
        StartCoroutine(cameraW());
    }
    private IEnumerator cameraW()
    {
        yield return new WaitForSeconds(1f);
        cameraManager.CameraWarp();
    }
}