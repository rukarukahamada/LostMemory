using System;
using System.Collections.Generic;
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

    //bool firstrest = true;

    //[SerializeField]
    //FastTravelWindow fastTravel;

    
    private string restName;

    private bool initialized = false; // 初期化フラグ（念のため）

    private void Start()
    {
        restName = this.gameObject.name;
        initialized = true;
    }


    //void Update()
    //{
    //    float distance = Vector3.Distance(transform.position, target.position);
    //    if (distance <= range)
    //    {
    //        check.enabled = true;
    //        if(firstrest==true)
    //        {
    //            //Debug.Log(fastTravel.limitCt);
    //            fastTravel.limitCt++;
    //            fastTravel.nameSarch(restName);
    //            firstrest = false;
    //        }
    //    }
    //    else if (distance > range)
    //    {
    //        check.enabled = false;
    //    }
    //}

    void Update()
    {
        if (!initialized || FastTravelManager.Instance == null) return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= range)
        {
            // プレイヤーが範囲内にいる間、チェックマークを有効化
            check.enabled = true;

            // ★ マネージャーにチェックを依頼
            if (!FastTravelManager.Instance.IsDiscovered(restName))
            {
                // ★ 初めて発見した場合のみ、マネージャー経由で発見処理を実行
                FastTravelManager.Instance.DiscoverNewArea(restName);

                // DiscoverNewArea 内で fastTravel.limitCt++ などが実行されます。
            }
        }
        else // 範囲外に出たとき
        {
            check.enabled = false;
        }
    }
}
