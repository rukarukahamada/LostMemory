using UnityEngine;
using UnityEngine.UI;

public class Enemy_HP : MonoBehaviour
{
    public Transform Target;
    public Vector3 offset = new Vector3(0, -1.0f, 0);
    private Camera mainCamera;
    public Slider enemy_HP_slider;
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
        //transform.position = Target.position + offset;
        //transform.forward = mainCamera.transform.forward;
    }
}
