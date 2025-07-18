using UnityEngine;
using UnityEngine.UI;

public class Enemy_HP : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, -2f, -1f);
    private Camera mainCamera;
    public Slider enemy_HP_slider;
    public GameObject HPCanvas;
    public RectTransform Enemy_HP_transform;
    private Enemy_HP_Manager enemy_HP_Manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        Enemy_HP_transform = GetComponent<RectTransform>();
        enemy_HP_Manager = GetComponent<Enemy_HP_Manager>();
    }

   
    // Update is called once per frame
    void LateUpdate()
    {
        if (target != null) 
        { 
            transform.position = target.position + offset;
            transform.forward = Camera.main.transform.forward;
        }
        
    }
}
