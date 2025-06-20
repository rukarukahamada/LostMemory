using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class restArea : MonoBehaviour
{
    public PlayerControler PlayerControler;
    public Player_HP_Manager PlayerHPManager;
    public Transform target;
    [Header("”»’è‹——£")]
    public float range = 3f;
    private bool triggerd = false; //In Out”»’è

    private InputAction rest;

    void Start()
    {
        var input =GetComponent<PlayerInput>();
        rest = input.actions["restArea"];
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position,target.position);
        if(distance<=range&&!triggerd)
        {
            triggerd = true;
            Debug.Log("in");
            if(rest.WasPressedThisFrame())
            {
                Debug.Log("r");
            }
            
        }
        else if(distance>range&&triggerd)
        {
            triggerd=false;
            Debug.Log("out");
        }

    }
}
