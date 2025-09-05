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
    [SerializeField]
    GameObject cancelButton;

    [SerializeField]
    GameObject titleCanvas;
    [SerializeField]
    GameObject BGMCanvas;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        //InputActionMap UIMap = playerInput.actions.FindActionMap("UI");
        BGMCanvas.SetActive(false);
        titleCanvas.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void start(string Main)
    {
        SEManager seManager = SEManager.Instance;
        seManager.SettingSelectSE();
        SceneManager.LoadScene(Main);

    }
    public void option(string Option)
    {
        SEManager seManager = SEManager.Instance;
        seManager.SettingSelectSE();
        BGMCanvas.SetActive(true);
        titleCanvas.SetActive(false);

    }
    public async UniTask exit()
    {
        SEManager seManager = SEManager.Instance;
        seManager.SettingSelectSE();
        await UniTask.Delay(1000);
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    public void cancel()
    {
        SEManager seManager = SEManager.Instance;
        seManager.SettingSelectSE();
        BGMCanvas.SetActive(false);
        titleCanvas.SetActive(true);
    }

    public void Exit_Button()
    {
        exit().Forget();
    }


}
