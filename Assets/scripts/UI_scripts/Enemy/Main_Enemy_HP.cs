using UnityEngine;
using UnityEngine.UI;

public class Main_Enemy_HP : MonoBehaviour
{
    public Slider main_Enemy_HP_Slider;
    public RectTransform Main_E_HP_transform;
    //public Transform anchor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (main_Enemy_HP_Slider == null)
            main_Enemy_HP_Slider = GetComponentInChildren<Slider>();

        
    }

    private void LateUpdate()
    {
        if (Main_E_HP_transform == null && main_Enemy_HP_Slider != null)
            Main_E_HP_transform = main_Enemy_HP_Slider.GetComponent<RectTransform>();
    }
}

   
