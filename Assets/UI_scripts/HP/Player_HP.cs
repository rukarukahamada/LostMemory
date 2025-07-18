using UnityEngine;
using UnityEngine.UI;

public class Player_HP : MonoBehaviour
{
    public RectTransform Player_HP_transform;
    private Player_HP_Manager player_HP_manager;

    public Slider player_HP_slider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player_HP_transform = GetComponent<RectTransform>();
        player_HP_manager = GetComponent<Player_HP_Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
