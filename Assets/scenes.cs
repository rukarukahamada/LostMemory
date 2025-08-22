using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class scenes : MonoBehaviour
{
    PlayerInput playerInput;

    InputAction decisionAction;
    InputAction upAction;
    InputAction downAction;

    [SerializeField]
    GameObject startButton;
    [SerializeField]
    GameObject optionButton;
    [SerializeField]
    GameObject exitButton;

    public bool SEChack = false;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        InputActionMap UIMap = playerInput.actions.FindActionMap("UI");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void start(string Main)
    {
        SEChack = true;
        
        SceneManager.LoadScene(Main);

    }
    public void option(string Option)
    {
        SEChack = true;
       
    }
    public void exit()
    {
        SEChack = true;
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }



}
