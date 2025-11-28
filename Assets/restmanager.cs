using System.Collections.Generic;
using UnityEngine;

// シーンを跨いで生き残るマネージャークラス
public class FastTravelManager : MonoBehaviour
{
    // シングルトンパターンでどこからでもアクセス可能にする
    public static FastTravelManager Instance { get; private set; }

    // ★発見済みの休息エリアの名前を格納するリスト
    private HashSet<string> discoveredRestAreas = new HashSet<string>();

    // 永続化処理を担当する FastTravelWindow への参照
    // 必要に応じて、fastTravel.limitCt の処理もこちらに移管することを推奨します
    [SerializeField]
    private FastTravelWindow fastTravelWindow;

    private void Awake()
    {
        // シングルトンの設定（シーン内に一つだけ存在することを保証）
        if (Instance == null)
        {
            Instance = this;
            // シーン切り替え時に破棄されないようにする（必要に応じて）
            // DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }

        // TODO: ここでセーブデータから discoveredRestAreas をロードする処理
    }

    // エリアが発見済みかどうかをチェックする関数
    public bool IsDiscovered(string restName)
    {
        return discoveredRestAreas.Contains(restName);
    }

    // 新しいエリアを発見した際の処理
    public void DiscoverNewArea(string restName)
    {
        if (!IsDiscovered(restName))
        {
            // 発見リストに追加
            discoveredRestAreas.Add(restName);

            // limitCt のインクリメント処理はマネージャーに集約
            //fastTravelWindow.limitCt++;
            fastTravelWindow.nameSarch(restName);

            //Debug.Log($"新エリアを発見しました: {restName} (現在の発見数: {fastTravelWindow.limitCt})");

            // TODO: ここでセーブデータに discoveredRestAreas の変更を保存する処理
        }
    }
}