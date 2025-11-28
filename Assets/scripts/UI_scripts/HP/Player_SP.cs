using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class Player_SP : MonoBehaviour
{
    [SerializeField]
    PlayerStatus psd;

    public Slider player_SP_slider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.Find("player ex");
        if (player == null)
            Debug.Log("プレイヤー名が変わった 用修正");
        psd = player.GetComponent<PlayerStatus>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player_SP_slider.value > psd.sp)
        {
            _ = Exe();///
        }
    }

    public async UniTask Exe()///
    {
        await UniTask.Yield(PlayerLoopTiming.Update);
        if (player_SP_slider.value > psd.sp)
        {

            player_SP_slider.value -= 0.05f;
        }
    }
}
