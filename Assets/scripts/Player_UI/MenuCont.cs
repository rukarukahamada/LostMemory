using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class MenuCont : MonoBehaviour
{
    [SerializeField] GameObject[] menuList;
    [SerializeField] EventSystem system;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnEnable()
    {
        system.firstSelectedGameObject = menuList[0];
    }
}
