//using System.Collections.Generic;
//using Unity.VisualScripting.Antlr3.Runtime;
//using UnityEngine;
//using UnityEngine.UI;

//public class FastTravelWindow : MonoBehaviour
//{
//    [SerializeField]
//    public int ct = 0;

//    [SerializeField]
//    public List<GameObject> point = new List<GameObject>();

//    [SerializeField]
//    public List<GameObject> warp = new List<GameObject>();

//    [SerializeField]
//    public List<GameObject> chack = new List<GameObject>();

//    [SerializeField]
//    public int limitCt = -1;

//    public List<bool> bools = new List<bool>();

//    // Start is called once before the first execution of Update after the MonoBehaviour is created

//    private void Start()
//    {
//        ct = 0;
//        Change();
//    }
//    public void OnUp()
//    {
//        ct--;
//        if (ct <= -1)
//        {
//            ct = 0;
//        }
//        else
//        {
//            Change();
//        }
//    }
//    public void OnDown()
//    {
//        ct++;
//        if (ct > limitCt)
//        {
//            ct = 1;
//        }
//        else
//        {
//            Change();
//        }
//        //for(int i=0;i<point.Count ;i++)
//        //{
//        //    if (warp[ct] == chack[i])
//        //    {
//        //        break;
//        //    }
//        //}


//    }
//    public void nameSarch(string name)
//    {
//        for(int n=0;n<point.Count;n++)
//        {
//            if (warp[n].name==name)
//            {
//                point[n].SetActive(true);
//            }
//        }

//    }

//    public void Change()
//    {
//        Outline outline = point[ct].GetComponent<Outline>();
//        Color transperentColor = outline.effectColor;
//        transperentColor.a = 255f;
//        outline.effectColor = transperentColor;
//        for (int i = 0; i < point.Count; i++)
//        {
//            if (ct == i) continue;
//            Outline outline1 = point[i].GetComponent<Outline>();
//            Color transperentColor1 = outline1.effectColor;
//            transperentColor1.a = 0f;
//            outline1.effectColor = transperentColor1;
//        }
//    }
//}

using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UI;
using System.Linq; // LINQを使用するために追加

public class FastTravelWindow : MonoBehaviour
{
    [SerializeField]
    public int ct = 0;

    [SerializeField]
    List<GameObject> point = new List<GameObject>();

    [SerializeField]
    public List<GameObject> warp = new List<GameObject>();

    [SerializeField]
    public List<GameObject> chack = new List<GameObject>(); // 利用可能（チェック済み）なワープポイントのリスト

    // limitCtは不要になるため削除するか、利用しない。

    // フィルタリングされた利用可能な選択肢のインデックスを保持するリスト
    public List<int> availableIndices = new List<int>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // 利用可能なポイントのリストを初期化し、最初の選択を設定
        UpdateAvailablePoints();
        ct = 0; // availableIndices 内でのインデックス
        Change();
    }

   
    

    public void OnUp()
    {
        if (availableIndices.Count <= 1) return; // 選択肢が0または1なら操作不要

        ct--;
        if (ct < 0)
        {
            ct = availableIndices.Count - 1; // 循環
        }
        Change();
    }

    public void OnDown()
    {
        if (availableIndices.Count <= 1) return; // 選択肢が0または1なら操作不要

        ct++;
        if (ct >= availableIndices.Count)
        {
            ct = 0; // 循環
        }
        Change();
    }

    /// <summary>
    /// 利用可能なポイントのインデックスリスト (availableIndices) を更新する
    /// </summary>
    private void UpdateAvailablePoints()
    {
        availableIndices.Clear();
        // warpリストとchackリストを比較し、chackにあるwarpに対応するpointのインデックスをavailableIndicesに追加
        for (int i = 0; i < warp.Count; i++)
        {
            if (chack.Contains(warp[i]))
            {
                availableIndices.Add(i);
                // 利用可能なポイントのみをアクティブにする（UI要素として表示）
                point[i].SetActive(true);
            }
            else
            {
                // 利用可能ではないポイントは非アクティブにする
                point[i].SetActive(false);
            }
        }

        // 利用可能なポイントがない場合
        if (availableIndices.Count == 0)
        {
            ct = -1; // 選択肢がないことを示す
        }
        else
        {
            // 選択インデックス (ct) を有効な範囲内に調整
            if (ct < 0 || ct >= availableIndices.Count)
            {
                ct = 0;
            }
        }
    }

    /// <summary>
    /// 指定された名前のワープポイントを検索し、それを利用可能（chackリストに追加）にし、選択肢を更新します。
    /// </summary>
    /// <param name="name">検索するワープポイントの名前</param>
    public void nameSarch(string name)
    {
        // chackリストにポイントを追加する処理
        for (int n = 0; n < warp.Count; n++)
        {
            if (warp[n].name == name)
            {
                // 該当するwarpポイントがまだchackリストになければ追加する
                if (!chack.Contains(warp[n]))
                {
                    chack.Add(warp[n]);
                }

                // point[n].SetActive(true) の処理は UpdateAvailablePoints() 内で行うようにしました。
                break; // 目的のポイントが見つかったのでループを抜ける
            }
        }

        // 選択肢のリスト（availableIndices）を更新
        UpdateAvailablePoints();

        // UIの選択表示をリフレッシュ（通常は新しいポイントの追加によって選択はリセットされるべきではないが、
        // ここでは Start() と同様に初期位置 (ct=0) を選択する）
        if (availableIndices.Count > 0)
        {
            // 新しいポイントが追加された場合でも、現在の選択位置 (ct) を維持したい場合は ct=0 の行を削除
            ct = 0;
            Change();
        }
    }

    public void Change()
    {
        if (availableIndices.Count == 0)
        {
            // 選択肢がない場合は何もしない
            return;
        }

        // 現在選択されている要素のpointリスト内でのインデックス
        int currentPointIndex = availableIndices[ct];

        // 1. 全てのポイントのアウトラインを透明にする (選択解除)
        foreach (int index in availableIndices)
        {
            Outline outline1 = point[index].GetComponent<Outline>();
            Color transperentColor1 = outline1.effectColor;
            transperentColor1.a = 0f;
            outline1.effectColor = transperentColor1;
        }

        // 2. 現在選択されているポイントのアウトラインを不透明にする (選択状態)
        Outline outline = point[currentPointIndex].GetComponent<Outline>();
        Color selectedColor = outline.effectColor;
        selectedColor.a = 255f; // 完全に不透明
        outline.effectColor = selectedColor;
    }
}