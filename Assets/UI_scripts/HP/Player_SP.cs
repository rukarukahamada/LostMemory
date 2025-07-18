using UnityEngine;
using UnityEngine.UI;

public class Player_SP : MonoBehaviour
{

    public Player_SP_Manager player_SP_manager;

    public Slider player_SP_slider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player_SP_manager = GetComponent<Player_SP_Manager>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
