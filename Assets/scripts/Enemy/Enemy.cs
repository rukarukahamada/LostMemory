using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField,Header("視野")] float angle = 45f;
    [SerializeField] float maxDi = 5f;
    [SerializeField,Header("視界から外れた時の追跡時間")] float lockOn = 5f;
    [SerializeField,Header("振り向き時間")] float rortetTime;
    [SerializeField,Header("移動速度")] float moveSpee;
    [SerializeField,Header("HP")] float hp;
    [SerializeField,Header("攻撃力")]public int damage;
    [SerializeField,Header("攻撃範囲")] float distance;
    [SerializeField,Header("攻撃できない時間")] float attackCT;
    [SerializeField, Header("攻撃エリア滞在時間")] public float areaTimer;

    bool serch, hunt;
    float loseSerchTime = 0;

    [HideInInspector] public GameObject targetObj;
    float rortTimer;
    float ct;
    GameObject attackArea;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ct = attackCT;
        attackArea = transform.Find("AttackArea").gameObject;
        attackArea.SetActive(false);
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
                var tarPos=targetObj.transform.position;
                tarPos.y = transform.position.y;
                ct += Time.deltaTime;
                if (Vector3.Dot((tarPos - transform.position).normalized, transform.forward) < 0) //プレイヤーが後ろに回った時
                {
                    rortTimer += Time.deltaTime;
                    if (rortTimer > rortetTime)
                    {
                        transform.Rotate(new Vector3(0, 180, 0)); //振り向き処理
                        rortTimer = 0;
                    }
                }
                else if (Vector3.Distance(tarPos, transform.position) < distance / 2)  //プレイヤーが攻撃範囲に侵入した時
                {
                    if (ct > attackCT)
                    {
                        ct = 0;
                        attackArea.SetActive (true);
                    }
                }
                else //プレイヤーの位置に移動
                {
                    transform.position = Vector3.MoveTowards(transform.position, tarPos, moveSpee * Time.deltaTime); 

                }
            }
            else //プレイヤーを追跡していない時
            {

            }
        }
        else //自身が死亡した時
        {
            hp = 0;
            Debug.Log("death");
        }
    }

    public void Serch()
    {
        var selfPos = transform.position;
        var target = targetObj.transform.position;
        var selfDir = transform.forward;

        var targetDir = target - selfPos;
        var targetDis = targetDir.magnitude;

        var cosHalf = Mathf.Cos(angle / 2 * Mathf.Deg2Rad);

        var innerProduct = Vector2.Dot(selfDir, targetDir.normalized);

        if (innerProduct > cosHalf && targetDis < maxDi)
        {
            loseSerchTime = 0;
            serch = true;
            hunt = true;
            Debug.Log("!!!");
        }
        else
            serch = false;
    }
}
