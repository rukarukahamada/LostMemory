using TMPro;
using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("プレイヤーを入れる")]
    public Transform target;

    [Header("検知範囲")]
    public float range;

    [Header("DoorMarkを入れる")]
    public TextMeshProUGUI check;

    [Header("つなっがているドア")]
    public GameObject connectDoor;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= range)
        {
            // プレイヤーが範囲内にいる間、チェックマークを有効化
            check.enabled = true;

        }
        else // 範囲外に出たとき
        {
            check.enabled = false;
        }
    }
    public void warp()
    {
        target.transform.position =connectDoor.transform.position; 
    }


}
