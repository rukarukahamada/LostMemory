using UnityEngine;
using UnityEngine.UI;

public class Enemy_HP : MonoBehaviour
{
    public Slider enemy_HP_slider;
    public RectTransform Enemy_HP_transform;
    //public Transform anchor;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (enemy_HP_slider == null)
            enemy_HP_slider = GetComponentInChildren<Slider>();

        
    }

    private void LateUpdate()
    {
        if (Enemy_HP_transform == null && enemy_HP_slider != null)
            Enemy_HP_transform = enemy_HP_slider.GetComponent<RectTransform>();
    }

}
