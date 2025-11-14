using UnityEngine;
using UnityEngine.UI;

public class Main_Player_SP : MonoBehaviour
{
    [SerializeField]
    PlayerSPData psd;

    public Slider main_player_SP_slider;

    

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.Find("player ex");
        if (player == null)
            Debug.Log("プレイヤー名が変わった 用修正");
        psd = player.GetComponent<PlayerSPData>();
    }

    // Update is called once per frame
    void Update()
    {
        main_player_SP_slider.value = psd.sp;

    }
}
