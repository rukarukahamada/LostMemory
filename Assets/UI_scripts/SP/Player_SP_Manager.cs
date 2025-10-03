using UnityEngine;
using System.Collections;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;
using System.Threading.Tasks;
using Common;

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
        private float limitSecond = 3;
        //現在の残り秒数
        public float currentSecond  = 0;

        // 変更数-スタミナ
        [SerializeField]
        public float Num { get; private set; } = 500;

        //最大スタミナ
        public float limitNum = 500;

        //秒間に増やす数。
        [SerializeField]
        public float increaseRate  = 1.3f;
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
                Debug.Log(limitSecond);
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
                Debug.Log("キャンセルされた。例外処理。");
            }
            finally
            {

            }
        }
    }
}
















    /*
    public float MAXSP = 500f;
    public float SP;

    public void DecrementSP(float _num){ 
        SP -= _num;
        ResetSPRegen();
    }


    //private float SPchange;


    [SerializeField]
    public Player_SP player_SP;
    [SerializeField]
    public Main_Player_SP main_Player_SP;
    [SerializeField]
    public PlayerControler playerControler;

    public float _SP_CoolTime = 3f;
    //private float nextTime = 0f;
    public float SP_Regene = 1.3f;///

    private CancellationTokenSource cts;

    private void Awake()
    {


        SP = MAXSP;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        main_Player_SP.main_player_SP_slider.value = MAXSP;
        player_SP.player_SP_slider.value = MAXSP;

        StartSPRegen();
    }

    // Update is called once per frame
    void Update()
    {
        //


        main_Player_SP.main_player_SP_slider.value = SP;

        if (player_SP.player_SP_slider.value > SP)
        {
            Exe();///
        }
        if (SP > MAXSP)
        {
            SP = MAXSP;
        }
        /*if (playerControler.SPchange == false)///
        {


            if (cts == null)
            {
                _ = SPDown();  // 非同期メソッドを開始（戻り値を無視）
            }
        }
        else
        {

            Debug.Log("12345");
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
            playerControler.SPchange = false;///
        }*/

    /*
        }


        public async UniTask WaitAndExe()///
        {
            await UniTask.Yield(PlayerLoopTiming.Update);
            if (player_SP.player_SP_slider.value > SP)
            {

                player_SP.player_SP_slider.value -= 0.05f;
            }
        }
        public async Task Exe()///
        {
            await WaitAndExe();
        }

        private void StartSPRegen()
        {
            // 既にタスクが実行中の場合は何もしない
            if (cts == null)
            {
                _ = SPHeal();
            }
        }


        /// <summary>
        /// SPを消費した際に、このメソッドを呼び出してSP回復をリセットします。
        /// </summary>
        public void ResetSPRegen()
        {
            cts?.Cancel();
            cts?.Dispose();
            //cts = null;

            // 新しい回復タスクを再開
            StartSPRegen();
        }
    */

    //CancellationTokenSource cts;
    //UniTask参考用
    //public async UniTask WaitAndExe()
    //{
    //    //掃除　同じものが呼び出されたら前に残っているものを消す
    //    cts?.Cancel();//ｃｔｓがあったらキャンセル
    //    cts?.Dispose();//破棄
    //    cts = new CancellationTokenSource();

    //    //Unityのコンポーネントが破壊されたら自動キャンセルするトークン（GetCancellationTokenOnDestroy()）と、先ほど作った cts.Token をリンクさせている。

    //つまり、「自分でキャンセル」か「オブジェクト破壊によるキャンセル」のどちらかが起きたらキャンセルされるトークンを作成。

    //linkToken は、この複数のキャンセルトークンのうちどれかがキャンセルされるとキャンセル状態になる。
    //    var linked = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, this.GetCancellationTokenOnDestroy());
    //    var linkToken = linked.Token;
    //    try
    //    {
    //        //1カウント待つ　awaitはこの文が終わらないと次に進まない　await asyncはセットじゃないといけない
    //        await UniTask.Yield(PlayerLoopTiming.Update,linkToken);
    //        Debug.Log("f");
    //    }
    //    catch(OperationCanceledException)
    //    {
    //        Debug.Log("キャンセルしました");
    //    }
    //    finally 
    //    { 
    //        //終わったらきれいにする
    //        cts = null;
    //    }

    //}
    /*
    毎回 WaitAndExe 呼ぶと、以前の処理はキャンセルされる（cts.Cancel()）。

新しい CancellationTokenSource を作り直し、オブジェクトの破壊と自分のキャンセル両方に対応できるトークンを作成。

1フレーム分の非同期待機をしてから処理（ここではログ）を実行。

もしキャンセルされれば例外処理でログを出す。

処理後はキャンセルトークンを解放。
    */


    //public void Test()
    //{
    //    //forget で同時処理

    //    WaitAndExe().Forget();

    //    WaitAndExe().Forget();
    //    Debug.Log("実行");
    //}
    /*
    bool Reset=false;

    CoolTimeBuilder coolTime= new CoolTimeBuilder();
    CoolTimeBuilder RegenTime = new CoolTimeBuilder();
    /*
    public void Test()
    {
        if (coolTime == null)
        {
            coolTime = new CoolTimeBuilder();
        }
        coolTime.LinkTo(gameObject)
            .SetTime(TimeSpan.FromSeconds(3))
            .OnStart(() => { RegenTime.Cancel(); })//タイマースタート初期処理
            .OnWarning(() => { coolTime.ResetSecond(); })//タイマー中に処理を行う場合
            .OnEnd(() => { })//タイマーが終わったタイミングで処理を行う場合
            .Run();
    }

    public void test2()
    {
        RegenTime.
            LinkTo(gameObject)
            .OnFixed(() => {
                SP += SP_Regene*Time.deltaTime;
                player_SP.player_SP_slider.value = SP;
            })
            .Endress().Run();
    }*/

    /// <summary>
    /// sp回復処理
    /// </summary>
    /// <returns></returns>
    /*
    public async UniTask SPHeal()
    {
        //Test();


        /*
        cts = new CancellationTokenSource();

        var linked = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, this.GetCancellationTokenOnDestroy());
        var linkToken = linked.Token;
        
        
            try
            {
                Debug.Log("test");
            if (Reset == true)
            {
                Debug.Log("aaaa");
                linked.Cancel();
            }
            else { 
            Reset = true;
            }
                await UniTask.Delay(TimeSpan.FromSeconds(_SP_CoolTime), cancellationToken: linkToken);
            Reset = false;    
            while (SP < MAXSP)
                {
                    //While文中にキャンセルすると自動でWhileから抜け出してくれる処理。
                    linkToken.ThrowIfCancellationRequested();

                    SP += SP_Regene;///
                    player_SP.player_SP_slider.value = SP;

                    await UniTask.Delay(100, cancellationToken: linkToken);
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log("クールタイムリセット");
            }
            finally
            {
                cts?.Dispose();
                cts = null;
            }
    }*/


//}
