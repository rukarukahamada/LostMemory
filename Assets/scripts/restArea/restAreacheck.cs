using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class restAreacheck : MonoBehaviour
{
    [Header("プレイヤーを入れる")]
    public Transform target;

    [Header("検知範囲")]
    public float range;

    [Header("チェックマーク")]
    public TextMeshProUGUI check;

    public string name;
    

    void Update()
    {
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance <= range)
        {
            check.enabled = true;
        }
        else if (distance > range)
        {
            check.enabled = false;
        }
    }
    
}
