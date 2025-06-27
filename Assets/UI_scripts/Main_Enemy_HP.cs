using UnityEngine;
using UnityEngine.UI;

public class Main_Enemy_HP : MonoBehaviour
{
    private Enemy_HP_Manager enemy_HP_Manager;
    public Slider main_Enemy_HP_Slider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy_HP_Manager = GetComponent<Enemy_HP_Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
