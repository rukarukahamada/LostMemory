using UnityEngine;
using System.Collections;

public class Player_SP_Manager : MonoBehaviour
{
   
    public float MAXSP = 500f;
    public float SP;

    [SerializeField]
    public Player_SP player_SP;
    [SerializeField]
    public Main_Player_SP main_Player_SP;
    
    private PlayerControlerSP playerControlerSP;


    private void Awake()
    {
        
        playerControlerSP = GetComponent<PlayerControlerSP>();
        SP = MAXSP;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        main_Player_SP.main_player_SP_slider.value = MAXSP;
        player_SP.player_SP_slider.value = MAXSP;
    }

    // Update is called once per frame
    void Update()
    {

        

        main_Player_SP.main_player_SP_slider.value = SP;

        if (player_SP.player_SP_slider.value > SP)
        {
            StartCoroutine(WaitAndExecute());
        }
        if (SP > MAXSP)
        {
            SP = MAXSP;
        }









    }
    IEnumerator WaitAndExecute()
    {


        yield return new WaitForSeconds(1f); // 1•b‘Ò‚Â

        // ‚±‚±‚É1•bŒã‚ÉŽÀs‚µ‚½‚¢ˆ—‚ð‘‚­
        if (player_SP.player_SP_slider.value > SP)
        {

            player_SP.player_SP_slider.value -= 0.05f;
        }
    }
}
