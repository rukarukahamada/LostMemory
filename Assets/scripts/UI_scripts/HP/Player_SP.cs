using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using static Player_SP_Manager;

public class Player_SP : MonoBehaviour
{
    [SerializeField]
    PlayerControler PC;

    public Slider player_SP_slider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (player_SP_slider.value > PC.SP) 
        {
            _ = Exe();///
        }
    }

    public async UniTask Exe()///
    {
        await UniTask.Yield(PlayerLoopTiming.Update);
        if (player_SP_slider.value > PC.SP)
        {

            player_SP_slider.value -= 0.05f;
        }
    }
}
