using UnityEngine;
using UnityEngine.UI;

public class Main_Player_HP : MonoBehaviour
{
    private Player_HP_Manager player_HP_manager;
    [SerializeField]
    private GameObject Player_HP_Manager;//
    
    public Slider main_player_HP_slider;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player_HP_manager = GetComponent<Player_HP_Manager>();
        

    }

    // Update is called once per frame
    void Update()
    {
        

    }


}
