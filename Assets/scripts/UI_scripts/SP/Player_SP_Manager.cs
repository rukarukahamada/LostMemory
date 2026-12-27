using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

//public float MAXSP = 500f; public float _SP_CoolTime = 3f; public float SP_Regene = 1.3f;

public class Player_SP_Manager : MonoBehaviour
{
    [SerializeField]
    public ExampleModel exampleSettings = new ExampleModel(null);

    [SerializeField]
    public Player_SP player_SP;
    [SerializeField]
    public Main_Player_SP main_Player_SP;

    /// <summary>
    /// 数値
    /// </summary>

    [System.Serializable]
    public class ExampleModel
    {
        public ExampleModel(GameObject _obje) { this.obje = _obje; }
        GameObject obje;
        //アクセッサ関数を作成していく。(例としてなので。アクセサで設定してもよい。）
        public bool GetEnable() { return enable; }

        /// <summary>
        /// スタミナ回復が有効か(Trueであれば有効とする
        /// </summary>
        private bool enable = true;
        /// <summary>
        /// 秒数
        /// </summary>
        [SerializeField]
        private float limitSecond = 2;
        //現在の残り秒数
        public float currentSecond  = 0;

        // 変更数-スタミナ
        [SerializeField]
        public float Num  = 750;

        //最大スタミナ
        public float limitNum = 750;

        //秒間に増やす数。
        [SerializeField]
        public float increaseRate  = 150f;
        /// <summary>
        /// 変更数消費-スタミナ消費
        /// </summary>
        /// <param name="_num"></param>
        public void Decrement(float _num)
        {
            Num -= _num;
            //ここはR3（UniRx）等を使うと視認性はよくなると思う。
            if (enable == true)
            {
                //falseに変更
                enable = false;
                //クールタイムが起動していた場合、キャンセル。
                //自動的に加算処理もキャンセルされる（使いまわしている為
                tokenSource?.Cancel();
                tokenSource?.Dispose();

                //ここで加算開始。
                OnEnable(obje).Forget();
            }
            //クールタイムが起動している為、クールタイムをリセットする
            else if (enable == false)
            {
                //進捗を0秒に
                currentSecond = 0;
            }
        }
        /// <summary>
        /// 変更数上昇-スタミナ回復
        /// </summary>
        /// <param name="_num"></param>
        public void Increment(float _num)
        {
            Num += _num;
            //有効化
            enable = true;
            if(Num > limitNum)
            {
                Num = limitNum;
            }
        }

        /// <summary>
        /// キャンセルトークン
        /// </summary>
        CancellationTokenSource tokenSource;
        /// <summary>
        /// 起動
        /// </summary>
        public async UniTask OnEnable(GameObject gameObject)
        {
            //ここでリンクさせる。(Tokenソースを生成する）
            tokenSource = CancellationTokenSource.CreateLinkedTokenSource(gameObject.GetCancellationTokenOnDestroy());
            var linkedToken = tokenSource.Token;

            //定義1:自動でEnableがfalseになればリセットされる(消費した時、クールタイムはリセットされる)
            //定義2:クールタイムが終了した時
            try
            {
                //初期化
                currentSecond = 0;
                while (currentSecond <= limitSecond)
                {
                    //キャンセルされていると例外にかけて、catchに行くようにする
                    linkedToken.ThrowIfCancellationRequested();

                    //秒数カウント
                    currentSecond += Time.deltaTime;
                    await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
                }
                //ここで一生加算し続ける。
                while (true)
                {
                    //キャンセルされていると例外にかけて、catchに行くようにする
                    linkedToken.ThrowIfCancellationRequested();
                    //起動
                    Increment(increaseRate * Time.deltaTime);

                    await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
                }
            }
            catch (OperationCanceledException)
            {

            }
            finally
            {

            }
        }
    }
}
