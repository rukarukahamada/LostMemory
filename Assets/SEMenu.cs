using Unity.VisualScripting;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;

public class SEMenu : MonoBehaviour
{
    PlayerInput playerInput;

    InputAction menuAction;
    InputAction decisionAction;
    InputAction backAction;
    InputAction rightAction;
    InputAction leftAction;

    public AudioSource audioSource;

    public AudioClip[] sounds;

    public AudioClip sound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        InputActionMap UIMap = playerInput.actions.FindActionMap("UI");
        menuAction = UIMap.FindAction("Menu");
        decisionAction = UIMap.FindAction("Decision");
        backAction = UIMap.FindAction("Back");
        rightAction = UIMap.FindAction("Right");
        leftAction = UIMap.FindAction("Left");
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInput.currentActionMap.name != ("UI")) return;

        if (menuAction.WasPressedThisFrame())
        {
            audioSource.PlayOneShot(sound);
        }
        if (backAction.WasPressedThisFrame())
        {
            audioSource.PlayOneShot(sound);
        }
        if (decisionAction.WasPressedThisFrame())
        {

        }
    }
}
