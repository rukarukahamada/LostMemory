using UnityEngine;

public class Enemy_Spear: MonoBehaviour

{
    [SerializeField, Header("視野")] float angle = 45f;
    [SerializeField] float maxDi = 5f;
    [SerializeField, Header("視界から外れた時の追跡時間")] float lockOn = 5f;
    [SerializeField, Header("振り向き時間")] float rortetTime;
    [SerializeField, Header("徘徊時移動速度")] float moveSpeed;
    [SerializeField, Header("戦闘時移動速度")] float battleSpeed;
    [SerializeField, Header("HP")] public float hp;
    [SerializeField, Header("最大HP")] public float MAXhp;
    [SerializeField, Header("攻撃力")] public int damage;
    [SerializeField, Header("攻撃判定範囲")] float distance;
    [SerializeField, Header("攻撃予告時間")] float atk_delay;
    [SerializeField, Header("攻撃できない時間")] float attackCT;
    [SerializeField, Header("攻撃エリアが消える時間")] public float areaTimer;
    [SerializeField, Header("徘徊するか")] bool wandering;
    [SerializeField, Header("徘徊する距離")] int wanArea;
    [SerializeField, Header("プレイヤーとの距離を保つ時の目標値")] GameObject targetDistance;

    [Header("animator")]
    [SerializeField] private Animator n_Animator;

    //索敵系
    bool serch, hunt;
    float loseSerchTime = 0;

    //攻撃系
    [HideInInspector] public bool attack = false;
    [HideInInspector] public GameObject targetObj;
    float rortTimer;
    float ct;
    [SerializeField,Header("AttackArea_Spear")]GameObject attackArea;
    GameObject mark;
    float atk_timer;
    [SerializeField] GameObject effect;

    //徘徊系
    Vector3 setPos;
    float wanTime;
    int wanMode;
    bool wandir;
    Vector3 latestPos;

    int reftleght = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //スポーンポイントを出現させる処理
        //GameObject spown = (GameObject)Resources.Load("SpownPosition");
        //GameObject instance = Instantiate(spown, transform.position, Quaternion.identity);
        //SpownPos sp = instance.GetComponent<SpownPos>();
        //sp.spownTarget = gameObject;
        //sp.enemyName = gameObject.name;

        //攻撃系
        ct = attackCT;
        attackArea = transform.Find("AttackArea_Spear").gameObject;
        attackArea.SetActive(false);
        mark = transform.Find("Attention_Spear").gameObject;
        if (mark == null)
            Debug.Log("aaaaa");
        mark.SetActive(false);
        atk_timer = atk_delay;

        //徘徊系
        setPos = transform.position;
        wanMode = -1;
    }

    // Update is called once per frame
    void Update()
    {
        if (hp > 0) //HPの残量
        {
            if (hunt && !serch) //プレイヤーを見失った時
            {
                loseSerchTime += Time.deltaTime; //見失った時間を計測
                if (loseSerchTime > lockOn) //一定時間経過
                {
                    loseSerchTime = 0; //追跡をやめる
                    targetObj = null;
                    hunt = false;
                }
            }
            if (hunt) //プレイヤーを追跡
            {
                Debug.Log("targetlookon");
                var tarPos = targetObj.transform.position; //プレイヤーの位置を記憶、更新
                tarPos.y = transform.position.y; //自身の高さを固定 
                wanTime = 0;
                ct += Time.deltaTime; //攻撃してからの時間を記憶

                if (Vector3.Dot((tarPos - transform.position).normalized, transform.forward) < 0) //プレイヤーが後ろに回った時
                {
                    rortTimer += Time.deltaTime;
                    if (rortTimer > rortetTime)
                    {
                        transform.Rotate(new Vector3(0, 180, 0)); //振り向き処理
                        rortTimer = 0;
                        effect.transform.localPosition = new Vector3(effect.transform.localPosition.x * -1, effect.transform.localPosition.y, effect.transform.localPosition.z);
                        reftleght = reftleght * -1;
                    }
                }
                
                else if (Vector3.Distance(tarPos, transform.position) < distance / 2 && ct > attackCT)  //プレイヤーが攻撃範囲に侵入て前回の攻撃からしばらく経過
                {
                    Debug.Log("attack");
                    Debug.Log(attack);
                    mark.SetActive(true); //マーク「！」を出す
                    effect.SetActive(false);
                    attack = true;
                    Debug.Log(attack);
                }
                else  // クールタイム中
                {
                    // 1. targetDistanceのローカルな位置（オフセット）を取得
                    // targetDistanceは槍敵（transform）の子なので、そのローカル座標（親からの相対位置）を取得します。
                    Vector3 localOffset = targetDistance.transform.localPosition;

                    // *** ここから変更点 ***
                    // targetDistanceのX座標とZ座標を入れ替える
                    // 入れ替えによって、敵がプレイヤーに対してどの位置に立とうとするかのオフセットが変わります。
                    float tempX = localOffset.x;
                    localOffset.x = localOffset.z;
                    localOffset.z = tempX;
                    // *** ここまで変更点 ***

                    // 2. 敵が目指すべき世界座標（ターゲットポジション）を計算
                    // tarPos (プレイヤーの世界座標) から、
                    // localOffset (targetDistanceの親からの相対位置 - 入れ替え後) を引くことで、
                    // 「targetDistanceをtarPosに重ねるために敵が立つべき位置」を計算します。
                    Vector3 targetSelfPos = tarPos - localOffset;
                    //Debug.Log(targetSelfPos);
                    // Y軸は元の敵の高さを維持（地面にめり込まないように）
                    targetSelfPos.y = transform.position.y;

                    // 3. 敵自身を目標位置へ移動させる
                    transform.position = Vector3.MoveTowards(
                        transform.position,   // 敵自身の現在の位置
                        targetSelfPos,        // 敵が目指す新しい位置
                        battleSpeed * Time.deltaTime // 1フレームあたりの移動量
                    );
                }
                //else //プレイヤーの位置に移動
                //{
                //    transform.position = Vector3.MoveTowards(transform.position, tarPos, battleSpeed * Time.deltaTime);
                //}
            }
            else //プレイヤーを追跡していない時
            {
                var wanPos = setPos;
                if (wandering) //徘徊モードがON
                {
                    Debug.Log("haikaion");
                    wanTime += Time.deltaTime;
                    if (wanTime > 2) //目的地に到着から動くまで
                    {
                        switch (wanMode) //徘徊手順 1 2 1 0 1 ...
                        {
                            case 0: //初期地より左側
                                wanPos.x = setPos.x - wanArea;
                                transform.position = Vector3.MoveTowards(transform.position, wanPos, moveSpeed / 3 * Time.deltaTime);
                                if (transform.position.x - wanPos.x < 0.5f && transform.position.x - wanPos.x > -0.5f)
                                {
                                    wanMode = 1;
                                    wandir = true;
                                    reftleght = reftleght * -1;
                                }
                                break;
                            case 1: //初期地点
                                wanPos.x = setPos.x;
                                transform.position = Vector3.MoveTowards(transform.position, wanPos, moveSpeed / 3 * Time.deltaTime);
                                if (transform.position.x - wanPos.x < 0.5f && transform.position.x - wanPos.x > -0.5f)
                                {
                                    if (wandir)
                                    {
                                        wanMode = 2;
                                        wanTime = 0; //目的地に到着
                                    }
                                    else
                                    {
                                        wanMode = 0;
                                        wanTime = 0; //目的地に到着
                                    }
                                }
                                break;
                            case 2: //初期地より右側
                                wanPos.x = setPos.x + wanArea;
                                transform.position = Vector3.MoveTowards(transform.position, wanPos, moveSpeed / 3 * Time.deltaTime);
                                if (transform.position.x - wanPos.x < 0.5f && transform.position.x - wanPos.x > -0.5f)
                                {
                                    wanMode = 1;
                                    wanTime = 0; //目的地に到着
                                    wandir = false;
                                    reftleght = reftleght * -1;
                                }
                                break;
                        }
                    }
                    if (Vector3.Dot((wanPos - transform.position).normalized, transform.forward) < 0) //次の目的地を向く
                    {
                        transform.Rotate(new Vector3(0, 180, 0)); //振り向き処理
                    }
                }
            }
            if (attack) //攻撃モード移行
            {
                Debug.Log("attackok");
                atk_timer -= Time.deltaTime;
                if (atk_timer <= 0) //攻撃実行
                {
                    Debug.Log("attacksitayo");
                    //n_Animator.SetTrigger("Attack");
                    ct = 0;
                    mark.SetActive(false);
                    atk_timer = atk_delay;
                    attackArea.SetActive(true); //攻撃判定の有るエリアを出現
                    effect.SetActive(true);
                }
            }
        }
        else //自身が死亡した時
        {
            hp = 0;
            n_Animator.SetBool("Death", true);
            Debug.Log("death");
        }
    }

    public void Serch() //プレイヤーの位置を出力
    {
        var selfPos = transform.position;
        var target = targetObj.transform.position;
        var selfDir = transform.forward;

        var targetDir = target - selfPos;
        var targetDis = targetDir.magnitude;

        var cosHalf = Mathf.Cos(angle * Mathf.Deg2Rad);

        var innerProduct = Vector2.Dot(selfDir, targetDir.normalized);

        if (innerProduct > cosHalf && targetDis < maxDi)
        {
            loseSerchTime = 0;
            serch = true;
            hunt = true;
        }
        else
            serch = false;
    }
}

