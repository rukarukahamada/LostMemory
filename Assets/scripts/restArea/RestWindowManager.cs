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

    [Header("RestWindow‚ð“ü‚ê‚é")]
    public GameObject WindowImage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WindowImage.SetActive(false);
        RestWindowInstance = this;
        
    }

    // Update is called once per frame
    public void OnRight()
    {
        outline_No.effectColor = Color.black;
        outline_Yes.effectColor = Color.white;
    }
    public void OnLeft()
    {
        outline_Yes.effectColor = Color.black;
        outline_No.effectColor = Color.white;
    }
}
