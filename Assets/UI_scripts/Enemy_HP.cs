using UnityEngine;
using UnityEngine.UI;

public class Enemy_HP : MonoBehaviour
{
    public Slider enemy_HP_slider;
    public RectTransform Enemy_HP_transform;
    private Vector3 offset = new Vector3(0, 2f, 0);
    private Enemy_HP_Manager enemy_HP_Manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Enemy_HP_transform = GetComponent<RectTransform>();
        enemy_HP_Manager = GetComponent<Enemy_HP_Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
