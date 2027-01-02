using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

/// <summary>
/// プレイヤーの挙動を制御するクラス
/// </summary>
public class PlayerController : MonoBehaviour
{
    [SerializeField] public int hp;
    [SerializeField] public int maxHp = 500;
    [SerializeField] float speed = 10.0f;
    [SerializeField] float dashSpeed = 1.5f;
    [SerializeField] float jumpPower = 5.0f;
    [SerializeField] float airSpeed = 0.5f;
    [SerializeField] float _rolling = 2f;
    [SerializeField] float stopRollSpeed = 5f;
    [SerializeField] float walkRollSpeed = 7f;
    [SerializeField] float dashRollSpeed = 10f;
    [SerializeField] float wallJumpX = 0.5f;
    [SerializeField] float wallJumpY = 6f;
    [SerializeField] float wallJumpCooltime = 0.25f;

    [SerializeField] float extraInvincibleTime = 0.3f;

    float rollCooldown = 0.5f;
    public bool isGround;
    private bool isRolling = false;
    public bool isTouchingWall;
    private bool isBlockWall = false;
    private bool isWallJumping = false;
    public bool isOneWayWall = false;
    public bool canWallJump = true;
    private float wallNormalX;
    private int normalLayer;
    private int invincibleLayer;
    private float lastRollTime = -Mathf.Infinity;
    public Rigidbody rb;
    [SerializeField] PlayerInput playerInput;

    [SerializeField] private Player_SP_Manager playerSp;

    PlayerStatus spData;

    [SerializeField] private restArea restArea;
    public float movementThreshold = 0.01f;

    public AudioClip select;
    AudioSource audioSource;

    [SerializeField] private Animator animator;

    [SerializeField] private ParticleSystem healEffect;
    [SerializeField] private float healDuration = 2f;
    [SerializeField] private int maxHealCount = 3;
    [SerializeField] private Text healCountText;
    [SerializeField] private float healCoolTime = 1.0f;
    private float lastHealTime = -Mathf.Infinity;
    private int currentHealCount = 0;
    private bool isHealing = false;

    [Header("Door_Managerを入れる"), SerializeField]
    private Door_Manager door_Manager;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        normalLayer = LayerMask.NameToLayer("Player");
        invincibleLayer = LayerMask.NameToLayer("Invincible");
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        spData = GetComponent<PlayerStatus>();

        UpdateHealCountUI();

    }

    private void Update()
    {
        if (rb == null || animator == null) return;
        bool isMoving = rb.linearVelocity.magnitude > movementThreshold;

        if (hp > 0)
        {
            //回復
            var healAction = playerInput.actions["Heal"];
            bool canHeal = (Time.time - lastHealTime) >= healCoolTime;
            //回復をする
            if (!isHealing && canHeal && !isRolling && isGround && currentHealCount < maxHealCount && healAction.WasPressedThisFrame())
            {
                StartCoroutine(HealRoutine());
            }

            //回避やジャンプをしていなければ
            if (!isRolling && !isWallJumping)
            {
                Vector2 move = playerInput.actions["Move"].ReadValue<Vector2>();
                bool isDashing = isGround && playerInput.actions["Sprint"].IsPressed() && isMoving == true && spData.sp > 0;
                float currentSpeed = speed;
                float moveX = move.x;
                // ただの壁に当たった時
                if (isBlockWall)
                {
                    // 移動入力全カット
                    moveX = 0f;
                    rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                }

                //移動速度の変化
                //走っている
                if (isDashing)
                {
                    currentSpeed *= dashSpeed;
                    spData.Process(0.04f);
                }
                //空中時の移動速度
                else if (!isGround)
                {
                    currentSpeed *= airSpeed;
                }
                //回復中の移動速度を下げる
                if (isHealing)
                {
                    currentSpeed *= 0.25f;
                }

                Vector3 velocity = rb.linearVelocity;
                velocity.x = moveX * currentSpeed;
                rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, 0);

                //入力状況に合わせて向きを変える
                if (move.x > 0)
                {
                    transform.localScale = new Vector3(1, transform.localScale.y, transform.localScale.z);
                }
                else if (move.x < 0)
                {
                    transform.localScale = new Vector3(-1, transform.localScale.y, transform.localScale.z);
                }
            }

            //アニメーション
            animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            animator.SetBool("isGround", isGround);
            animator.SetBool("isRolling", isRolling);

            //左右移動していて、地上にいて、回避行動をしていない時
            if (isMoving && isGround && !isRolling)
            {
                animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            }
            else
            {
                animator.SetFloat("Speed", 0f);
            }

            // ジャンプ
            //ジャンプボタンを押した時に、スタミナが有り、回復をしていなければ
            if (playerInput.actions["Jump"].WasPressedThisFrame() && spData.sp > 0 && !isHealing)
            {
                // 地面にいたとき
                if (isGround)
                {
                    NormalJump();
                }
                // 地面に触れておらず、壁に触れていて、壁ジャンプができるなら
                else if (!isGround && isTouchingWall && canWallJump)
                {
                    StartCoroutine(WallJump());
                    float dir = -Mathf.Sign(wallNormalX);
                    rb.linearVelocity = new Vector3(dir * wallJumpX, wallJumpY, 0);
                    isOneWayWall = false;
                }
            }

            // 回避
            //回避ボタンを押した時に、スタミナが有り、回復をしておらず、地面に触れていて、前回の回避行動から一定の時間が経過していれば
            if (playerInput.actions["Roll"].WasPressedThisFrame() && spData.sp > 0 && !isHealing && isGround && Time.time - lastRollTime > rollCooldown)
            {
                animator.SetTrigger("Roll");
                float direction = Mathf.Sign(transform.localScale.x);
                StartCoroutine(PerformRoll(direction));
                lastRollTime = Time.time;
                spData.Process(50);
            }

            //メニューボタンを押した
            if (playerInput.actions["Menu"].WasPressedThisFrame())
            {
                selectSE();
                playerInput.SwitchCurrentActionMap("UI");

            }

            //移動ボタンを押した時、休憩場所に居なければ
            if (playerInput.actions["restArea_intaract"].WasPressedThisFrame() && restArea.RestCheack == false)
            {
                //休憩場所に入る
                if (restArea.triggerd == true)
                {
                    playerInput.SwitchCurrentActionMap("RestArea");
                    restArea.Onbutton();
                }
                //Map移動時
                if (restArea.triggerd == false)
                {
                    door_Manager.selectwarp();
                }
            }
        }
    }

    /// <summary>
    /// 回避行動処理
    /// </summary>
    /// <param name="direction">移動方向</param>
    private IEnumerator PerformRoll(float direction)
    {
        isRolling = true;
        //レイヤーを回避時用のに変更
        gameObject.layer = invincibleLayer;

        // 回避開始位置
        Vector3 startPos = transform.position;
        // 回避の移動距離
        float rollDist = Mathf.Abs(_rolling);
        // 回避の目標位置
        Vector3 targetPos = startPos + new Vector3(direction * rollDist, 0, 0);
        // 現在の移動速度を取得
        float currentMoveSpeed = Mathf.Abs(rb.linearVelocity.x);

        // 回避の移動速度の決定
        float effectiveSpeed;
        if (currentMoveSpeed < movementThreshold)
        {
            effectiveSpeed = stopRollSpeed;                 //移動していない時、ゆっくり
        }
        else if (playerInput.actions["Sprint"].IsPressed())
        {
            effectiveSpeed = dashRollSpeed;                 //走っているときは、速く
        }
        else
        {
            effectiveSpeed = walkRollSpeed;                 //歩いているときは、中間ぐらい
        }

        // 回避行動の所要時間
        float duration = rollDist / effectiveSpeed;
        float elapsed = 0f;
        Vector3 rollDirection = new Vector3(direction, 0, 0); // X軸方向の移動

        while (elapsed < duration)
        {
            // 衝突判定を行いながら進行
            Vector3 newPos = Vector3.Lerp(startPos, targetPos, elapsed / duration);

            // 前方に障害物がある場合、回避行動を停止
            int wallMask = LayerMask.GetMask("wall");
            if (Physics.Raycast(newPos, rollDirection, out _, 0.5f, wallMask)) // 衝突判定距離を調整
            {
                // 衝突した場合、回避行動を停止
                rb.linearVelocity = Vector3.zero;
                break;
            }
            // 衝突しなければ移動
            rb.linearVelocity = new Vector3(rollDirection.x * effectiveSpeed, rb.linearVelocity.y, rb.linearVelocity.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        // 最終的な位置に移動
        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0); // Y軸の速度はそのままでX軸の速度だけをリセット
        isRolling = false;
        //レイヤーを戻す
        StartCoroutine(DelayReturnLayer(extraInvincibleTime));
    }

    /// <summary>
    /// レイヤーを指定秒後に戻す
    /// </summary>
    /// <param name="delay">指定する秒数</param>
    private IEnumerator DelayReturnLayer(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.layer = normalLayer;
    }

    /// <summary>
    /// 回復処理
    /// </summary>
    private IEnumerator HealRoutine()  //　回復
    {
        isHealing = true;
        currentHealCount++;

        //Attack入力を無効化
        playerInput.actions["Attack"].Disable();

        //エフェクトを再生
        if (healEffect != null)
        {
            healEffect.Play();
        }

        //回復の時間
        float waitTime = healEffect != null ? healEffect.main.duration : healDuration;
        float elaped = 0f;
        while (elaped < waitTime)
        {
            // キャンセルされた
            if (!isHealing)
            {
                yield break;
            }
            elaped += Time.deltaTime;
            yield return null;
        }

        // キャンセルされた
        if (!isHealing)
        {
            yield break;
        }

        //回復を実行
        int healAmount = Mathf.RoundToInt(maxHp * 0.5f);
        hp = Mathf.Min(hp + healAmount, maxHp);
        rb.linearVelocity = Vector3.zero;
        UpdateHealCountUI();

        //Attack入力を有効化
        playerInput.actions["Attack"].Enable();

        isHealing = false;
        lastHealTime = Time.time;
    }

    /// <summary>
    /// 回復の回数を更新
    /// </summary>
    private void UpdateHealCountUI()
    {
        if (healCountText != null)
        {
            int remaining = maxHealCount - currentHealCount;
            healCountText.text = $"H:体力回復 : {remaining} / {maxHealCount}";
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        isTouchingWall = false;
        wallNormalX = 0f;
        isBlockWall = false;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (collision.gameObject.CompareTag("Ground"))
            {
                // 地面判定(Groundタグのみ)
                if (contact.normal.y > 0.7f)
                {
                    isGround = true;
                }

                // 壁ジャンプ可能な壁（Groundタグの側面だけ）
                if (Mathf.Abs(contact.normal.x) > 0.7f)
                {
                    isTouchingWall = true;
                    wallNormalX = contact.normal.x;
                }
            }

            // ただの壁
            if (collision.gameObject.CompareTag("Wall"))
            {
                isBlockWall = true;
            }
            // すり抜ける床
            if (collision.gameObject.CompareTag("OneWay"))
            {
                if (contact.normal.y > 0.7f)
                {
                    isGround = true;
                }
                if (Mathf.Abs(contact.normal.x) > 0.6f)
                {
                    isTouchingWall = true;
                    isOneWayWall = true;
                    wallNormalX = contact.normal.x;
                }
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall"))
        {
            isGround = false;
            isTouchingWall = false;
            isBlockWall = false;
            wallNormalX = 0f;
        }
    }

    /// <summary>
    /// 通常ジャンプ処理
    /// </summary>
    void NormalJump()
    {
        rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        isGround = false;
        spData.Process(25);
        animator.SetTrigger("Jump");
    }

    /// <summary>
    /// 壁ジャンプ処理
    /// </summary>
    IEnumerator WallJump()
    {
        canWallJump = false;
        isWallJumping = true;

        // 壁の逆方向へ
        float dir = Mathf.Sign(wallNormalX);

        // 速度リセット
        rb.linearVelocity = Vector3.zero;
        yield return null;

        // 斜め上へジャンプ
        Vector3 jumpVec = new Vector3(dir * wallJumpX, wallJumpY, 0);

        rb.AddForce(jumpVec, ForceMode.Impulse);
        spData.Process(25);
        animator.SetTrigger("Jump");
        yield return new WaitForSeconds(0.15f);
        isWallJumping = false;
        yield return new WaitForSeconds(wallJumpCooltime);　// 連打防止
        canWallJump = true;
    }

    /// <summary>
    /// 音を再生する
    /// </summary>
    void selectSE()
    {
        audioSource.PlayOneShot(select);
    }

    /// <summary>
    /// 回復の停止
    /// </summary>
    public void CancelHeal()
    {
        if (!isHealing) return;

        // エフェクト停止
        if (healEffect != null)
        {
            healEffect.Stop();
        }

        // 回復回数を元に戻す
        currentHealCount--;
        UpdateHealCountUI();

        isHealing = false;
        playerInput.actions["Attack"].Enable();
    }

    /// <summary>
    /// 回復の回数をリセット
    /// </summary>
    public void ResetHealCount()
    {
        currentHealCount = 0;
        UpdateHealCountUI();
    }

}
