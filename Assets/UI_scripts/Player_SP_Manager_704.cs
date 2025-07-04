using UnityEngine;
using System.Collections;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;
using System.Threading.Tasks;


public class Player_SP_Manager_704: MonoBehaviour
{
   
    public float MAXSP = 500f;
    public float SP;

    //private float SPchange;


    [SerializeField]
    public Player_SP player_SP;
    [SerializeField]
    public Main_Player_SP main_Player_SP;
    [SerializeField]
    public PlayerControlerSP playerControler;

    public float _SP_CoolTime = 3f;
    private float nextTime = 0f;
    public float SP_Regene = 1.3f;///
    

    private void Awake()
    {
        
       
        SP = MAXSP;
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        main_Player_SP.main_player_SP_slider.value = MAXSP;
        player_SP.player_SP_slider.value = MAXSP;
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
        if (playerControler.SPchange==false)///
        {
            
            
            if (cts == null)
            {
                _ = SPDown();  // 非同期メソッドを開始（戻り値を無視）
            }
        }
        else
        {
            
            
            cts?.Cancel();
            cts = null;
            playerControler.SPchange = false;///
        }


    }

    //かえる予定
    //IEnumerator WaitAndExecute()
    //{


    //    yield return new WaitForSeconds(1f); // 1秒待つ

    //    // ここに1秒後に実行したい処理を書く
    //    if (player_SP.player_SP_slider.value > SP)
    //    {

    //        player_SP.player_SP_slider.value -= 0.05f;
    //    }
    //}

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


    CancellationTokenSource cts;

    public async UniTask SPDown()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = new CancellationTokenSource();
        

        var linked = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, this.GetCancellationTokenOnDestroy());
        var linkToken = linked.Token;
        try
        {


            await UniTask.Delay(TimeSpan.FromSeconds(_SP_CoolTime), cancellationToken: linkToken);
            while (SP <= MAXSP)
            {
                // 毎ループで現在の移動状態を取得
                //bool isMoving = playerControler.rb.linearVelocity.magnitude > playerControler.movementThreshold;///

                //if (playerControler.SPchange==false)///
                //{
                SP += SP_Regene;///
                player_SP.player_SP_slider.value += SP_Regene;///
                //}

                // SPがMAXSPを超えないように制限（念のため）
                if (SP > MAXSP)
                {
                    SP = MAXSP;
                    break;
                }
                await UniTask.Delay(100, cancellationToken: linkToken);
            }
        }
        catch (OperationCanceledException) 
        {
            Debug.Log("クールタイムリセット");
        }
        finally
        {
            cts = null;
        }


    }

    
}
