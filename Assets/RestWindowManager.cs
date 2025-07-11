using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RestWindowManager : MonoBehaviour
{
    public static RestWindowManager RestWindowInstance;

    [SerializeField]
    private Outline outline_Yes;
    [SerializeField]
    private Outline outline_No;

    private InputAction decision;

    [Header("RestWindow‚ð“ü‚ê‚é")]
    public GameObject WindowImage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WindowImage.SetActive(false);
        var input = GetComponent<PlayerInput>();
        decision = input.actions["restArea_decision"];
        RestWindowInstance = this;
        
    }

    // Update is called once per frame
    public void OnRight()
    {
        outline_No.effectColor = Color.white;
        outline_Yes.effectColor = Color.black;
        if(decision.WasPressedThisFrame())
        {
            WindowImage.SetActive(false);
        }
    }
    public void OnLeft()
    {
        outline_Yes.effectColor = Color.white;
        outline_No.effectColor = Color.black;
        if (decision.WasPressedThisFrame())
        {
            WindowImage.SetActive(false);
        }
    }
}
