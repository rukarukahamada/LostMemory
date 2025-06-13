using UnityEngine;
using UnityEngine.UI;

public class Main_Player_SP : MonoBehaviour
{
    

    public Player_SP_Manager player_SP_manager;

    public Slider main_player_SP_slider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        player_SP_manager = GetComponent<Player_SP_Manager>();
        main_player_SP_slider = GetComponent<Slider>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
