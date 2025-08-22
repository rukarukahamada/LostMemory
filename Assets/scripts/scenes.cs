using UnityEngine;
using UnityEngine.SceneManagement;

public class scenes : MonoBehaviour
{

    [SerializeField]
    GameObject startButton;
    [SerializeField]
    GameObject optionButton;
    [SerializeField]
    GameObject exitButton;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void start(string Main)
    {
        SceneManager.LoadScene(Main);
    }
    public void option(string Option)
    {

    }
    public void exit()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
