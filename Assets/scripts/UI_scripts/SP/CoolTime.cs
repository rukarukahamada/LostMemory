using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

namespace Common
{
    /// <summary>
    /// クールタイムイベントまとめ
    /// </summary>
    public class CoolTimeEvents
    {
        public Action OnStart;
        public Action OnUpdate;
        public Action OnEnd;
        public Action OnWarning;
    }

    /// <summary>
    /// クールタイム実行部分
    /// </summary>
    public class CoolTime
    {
        private float CurrentTime = 0;
        private float LimitTime = 0;

        private GameObject DestroylinkObject;
        private CancellationTokenSource token;

        private bool UseTimeScale = false;
        private bool CoolTimeActive = false;
        private bool Endress = false;
        private bool Fixed = false;
        private CoolTimeEvents events;

        public async UniTask Run(TimeSpan time, GameObject destroylinkObject, bool _fixed, bool _endress, bool useTimeScale, CoolTimeEvents events)
        {
            if (CoolTimeActive)
            {
                events?.OnWarning?.Invoke();
                return;
            }

            token = CancellationTokenSource.CreateLinkedTokenSource(destroylinkObject.GetCancellationTokenOnDestroy());
            var linkedToken = token.Token;

            try
            {
                CoolTimeActive = true;
                CurrentTime = 0;
                LimitTime = (float)time.TotalSeconds;

                DestroylinkObject = destroylinkObject;
                UseTimeScale = useTimeScale;
                Endress = _endress;
                Fixed = _fixed;
                this.events = events;

                events?.OnStart?.Invoke();

                float start = UseTimeScale ? Time.time : Time.unscaledTime;

                while (true)
                {
                    linkedToken.ThrowIfCancellationRequested();

                    float elapsed = (UseTimeScale ? Time.time : Time.unscaledTime) - start;
                    CurrentTime = elapsed;

                    events?.OnUpdate?.Invoke();

                    if (!Endress && elapsed >= LimitTime)
                        break;
                    
                    if (Fixed)
                        await UniTask.Yield(PlayerLoopTiming.FixedUpdate, linkedToken);
                    else
                        await UniTask.Yield(PlayerLoopTiming.Update, linkedToken);
                }
            }
            catch (OperationCanceledException){}
            finally
            {
                events?.OnEnd?.Invoke();

                token?.Dispose();
                token = null;
                CoolTimeActive = false;
            }
        }
        // 強制終了
        public void Cancel()
        {
            token?.Cancel();
            token?.Dispose();
            token = null;
            CoolTimeActive = false;
        }

        // クールタイムを終了してすぐ開始処理だけ再実行-Then関数等にかなり非常に相性が悪い為凍結。
        /*
        public void CancelAndRestart()
        {
            token?.Cancel();
            token?.Dispose();
            token = null;
            CoolTimeActive = false;
            Run(TimeSpan.FromSeconds(LimitTime), DestroylinkObject, Fixed, Endress, UseTimeScale, events).Forget();
        }
        */
        // 延長/短縮

        public void Plus(float plus) => LimitTime += plus;
        public void Down(float down) => LimitTime -= down;

        /// <summary>
        /// リセット
        /// </summary>
        public void ResetSecond() { CurrentTime = 0; }
        // アクセッサ
        public float GetRemainingTime() => Endress ? 0 : Mathf.Max(0, LimitTime - CurrentTime);
        // 上限時間
        public float GetLimitTime() => LimitTime;
        //現在どれだけ時間を使ったか。
        public float GetTotalTime() => CurrentTime;


        //時間割合。
        public float GetPercentTime() => CurrentTime/LimitTime;
        public bool IsActive() => CoolTimeActive;
    }

    /// <summary>
    /// クールタイム用ビルダー（Then対応フル機能版）
    /// </summary>
    public class CoolTimeBuilder
    {
        private GameObject linkObj;

        private TimeSpan time;
        //FixUpdateを起動しているかどうか
        private bool fix = false;
        private bool endress = false;
        private bool useTimeScale = true;

        private TimeSpan afterTime;
        private bool onAfterTime = false;

        private CoolTimeEvents events = new CoolTimeEvents();

        private CoolTime coolTime = null;
        //private CoolTime afterCoolTime = null;

        //Then本体。Builderを内部で複数持つことで絶妙なものを作成する。
        private List<CoolTimeBuilder> thenChain = new List<CoolTimeBuilder>();

        private bool BaseActive = false;
        private CoolTimeBuilder Current;
        // ---------- Builder生成 ----------
        public static CoolTimeBuilder Create() => new CoolTimeBuilder();
        public CoolTimeBuilder LinkTo(GameObject obj) { linkObj = obj; return this; }
        public CoolTimeBuilder SetTime(TimeSpan t) { time = t; return this; }
        public CoolTimeBuilder SetAfterTime(TimeSpan t) { afterTime = t; onAfterTime = true; return this; }
        public CoolTimeBuilder UseTimeScale(bool use = true) { useTimeScale = use; return this; }
        public CoolTimeBuilder Endress(bool use = true) { endress = use; return this; }
        // イベント
        public CoolTimeBuilder OnStart(Action act) { if (BaseActive == false) { events.OnStart = act; } return this; }
        public CoolTimeBuilder OnUpdate(Action act) { if (BaseActive == false) { fix = false; events.OnUpdate = act; } return this; }
        public CoolTimeBuilder OnFixed(Action act) { if (BaseActive == false){ fix = true; events.OnUpdate = act; } return this; }
        public CoolTimeBuilder OnEnd(Action act) { if (BaseActive == false) { events.OnEnd = act; } return this; }
        public CoolTimeBuilder OnWarning(Action act) { if (BaseActive == false) events.OnWarning = act; return this; }

        public void ResetSecond() { Current.coolTime.ResetSecond(); }

        // Thenチェーン
        public CoolTimeBuilder Then(Func<CoolTimeBuilder, CoolTimeBuilder> next)
        {
            if (BaseActive==false)
            {
                var builder = new CoolTimeBuilder();
                builder.linkObj = this.linkObj; // 最初の LinkTo を継承
                thenChain.Add(next(builder));
            }
            return this;
        }

        // ---------- Builderから操作系 ----------
        public void Cancel() => Current.coolTime?.Cancel();
        /// <summary>
        /// Thenも処理も全てキャンセルする
        /// </summary>
        public void AllCancel()
        {
            Current.coolTime?.Cancel();
            foreach(var chain in thenChain)
            {
                chain.coolTime?.Cancel();
            }
        }
        /// <summary>
        /// 延長
        /// </summary>
        /// <param name="plus"></param>
        public void Plus(float plus) => Current.coolTime?.Plus(plus);
        /// <summary>
        /// 短縮
        /// </summary>
        /// <param name="down"></param>
        public void Down(float down) => Current.coolTime?.Down(down);

        // ---------- Builderから取得系(通常の方） ----------
        public float GetRemainingTime() => Current.coolTime?.GetRemainingTime() ?? 0f;
        /// <summary>
        /// 制限時間取得
        /// </summary>
        /// <returns></returns>
        public float GetLimitTime() => Current.coolTime?.GetLimitTime() ?? (float)time.TotalSeconds;
        public bool IsActive() => Current.coolTime?.IsActive() ?? false;
        /// <summary>
        /// 経過時間取得
        /// </summary>
        /// <returns></returns>
        public float GetTotalTime() => Current.coolTime?.GetTotalTime() ?? 0f;

        public float GetPercentTime() => Current.coolTime?.GetPercentTime() ?? 1f;
        // ---------- 実行 ----------
        public CoolTimeBuilder Run()
        {
            if (linkObj == null)
                throw new InvalidOperationException("LinkTo が設定されていません。必ず LinkTo() を呼んでください。");

            RunInternal().Forget();
            return this;
        }
        
        // 内部処理（Then対応）
        private async UniTaskVoid RunInternal()
        {
            if (BaseActive == false) {
                BaseActive = true;
                Current = this;

                //通常処理
                await RunInternalForThen();

                //Then内処理実行
                foreach (var nextBuilder in thenChain)
                {
                    //Linkedオブジェクトは共通なので破棄された場合、実行しないようにする
                    if (linkObj == null){return;}
                        Current = nextBuilder;
                    await nextBuilder.RunInternalForThen();
                }
                BaseActive = false;
            }
            else
            {
                //ここで現在のWarning実行
                Current.coolTime.Run(time, linkObj, fix, endress, useTimeScale, events).Forget();
            }
        }
        // Then用内部処理
        private async UniTask RunInternalForThen()
        {
            if (coolTime == null)
                coolTime = new CoolTime();
            await coolTime.Run(time, linkObj, fix, endress, useTimeScale, events);
        }
    }
}
