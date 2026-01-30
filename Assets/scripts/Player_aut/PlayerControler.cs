using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;


public class PlayerControler : MonoBehaviour
{
    [SerializeField] public int hp;
    [SerializeField] public int maxhp = 500;
    [SerializeField] float Pspeed = 10.0f;
    [SerializeField] float Dspeed = 1.5f;
    [SerializeField] float Pjump = 5.0f;
    [SerializeField] float airSpeed = 0.5f;
    [SerializeField] float _rolling = 2f;
    [SerializeField] float stopRollSpeed = 5f;
    [SerializeField] float walkRollSpeed = 7f;
    [SerializeField] float dashRollSpeed = 10f;
    [SerializeField] float wallJumpX = 0.5f;
    [SerializeField] float wallJumpY = 6f;
    [SerializeField] float wallJumpCooltime = 0.25f;

    [SerializeField] float extraInvincibleTime = 0.3f;
    
   
    float duration;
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
    public Rigidbody rb;//
    [SerializeField] PlayerInput playerinput;

    [SerializeField] private Player_SP_Manager playersp;//

    PlayerStatus spData;

    [SerializeField] private restArea restArea;
    public float movementThreshold = 0.01f; // ����ȉ��̑��x�́u�~�܂��Ă���v�ƌ��Ȃ�//
   // public bool SPchange = false;/////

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

    // public bool airAttack;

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
        startTime();

        audioSource = GetComponent<AudioSource>();

        //animator = GetComponent<Animator>();

        spData = GetComponent<PlayerStatus>();

        UpdateHealCountUI();

    }
    private async Task startTime()
    {
        await UniTask.Yield(PlayerLoopTiming.Update);
        await UniTask.Yield(PlayerLoopTiming.Update);
        
        
    }


    private void Update()
    {
        if (rb == null || animator == null || hp <= 0) return;
        bool isMoving = rb.linearVelocity.magnitude > movementThreshold;//

        if (hp > 0)
        {
            //回復
            var healAction = playerinput.actions["Heal"];
            bool canHeal = (Time.time - lastHealTime) >= healCoolTime;

            if (!isHealing && canHeal && !isRolling && isGround && currentHealCount < maxHealCount && healAction.WasPressedThisFrame())
            {
                Debug.Log("🟢 Heal 発動！");
                StartCoroutine(HealRoutine());
            }

            //if (isRolling) return;
            if (!isRolling && !isWallJumping)
            {
                Vector2 move = playerinput.actions["Move"].ReadValue<Vector2>();
                bool isDashing = isGround && playerinput.actions["Sprint"].IsPressed() && isMoving == true && spData.sp > 0;//
                float currentSpeed = Pspeed;
                float moveX = move.x;
                if (isBlockWall) // ただの壁に当たった時
                {
                    // 移動入力全カット
                    moveX = 0f;
                    rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                }
                else if (isOneWayWall)
                {
                    if(Mathf.Sign(moveX) == -Mathf.Sign(wallNormalX))
                    {
                        moveX = 0f;
                    }
                }
                
                /*else if (isTouchingWall)　// 壁ジャンプできる壁に当たった時(Groundタグ)
                {
                    if (Mathf.Sign(moveX) == -Mathf.Sign(wallNormalX))
                    {
                        moveX = 0f;
                    }
                }*/

                if (isDashing)
                {
                    currentSpeed *= Dspeed;

                    spData.Prosess(0.04f);
                }
                else if (!isGround)
                {
                    currentSpeed *= airSpeed;
                }
                if (isHealing)
                {
                    currentSpeed *= 0.25f;
                }


                Vector3 velocity = rb.linearVelocity;
                velocity.x = moveX * currentSpeed;
                rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, 0);

                if (move.x > 0)
                {
                    transform.localScale = new Vector3(1, transform.localScale.y, transform.localScale.z);
                }
                else if (move.x < 0)
                {
                    transform.localScale = new Vector3(-1, transform.localScale.y, transform.localScale.z); // ������
                }
            }

           
            //アニメーション
            animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            animator.SetBool("isGround", isGround);
            //animator.SetBool("isMoving", isMoving);
            animator.SetBool("isRolling", isRolling);

            if (isMoving && isGround && !isRolling)
            {
                animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
                Debug.Log("Speed = " + animator.GetFloat("Speed"));
            }
            else
            {
                animator.SetFloat("Speed", 0f);
            }

            // ジャンプ
            bool JumpPressed = playerinput.actions["Jump"].WasPressedThisFrame();
            // 通常ジャンプ
            if (!isHealing && isGround && JumpPressed && spData.sp > 0)
            {
                NormalJump();
            }
            // 壁ジャンプ
            else if ( !isHealing && !isGround && isTouchingWall && JumpPressed && canWallJump && spData.sp > 0)
            {
                StartCoroutine(WallJump());
            }
            if (JumpPressed && isTouchingWall)
            {
                float dir = -Mathf.Sign(wallNormalX);
                rb.linearVelocity = new Vector3(dir * wallJumpX, wallJumpY, 0);
                isOneWayWall = false;
            }
            

            // ローリング
            if (!isHealing && isGround && playerinput.actions["Roll"].WasPressedThisFrame() && Time.time - lastRollTime > rollCooldown && spData.sp > 0)
            {
                animator.SetTrigger("Roll");
                float direction = Mathf.Sign(transform.localScale.x);
                StartCoroutine(PerformRoll(direction));
                lastRollTime = Time.time;
                spData.Prosess(50);
                //SPchange = true;/////
            }
            //���j���[
            if (playerinput.actions["Menu"].WasPressedThisFrame())
            {
                selectSE();
                Debug.Log("MENU:true");
                playerinput.SwitchCurrentActionMap("UI");

            }
            if (restArea.triggerd == true && restArea.RestCheack == false&&playerinput.actions["restArea_intaract"].WasPressedThisFrame()) 
            {
                Debug.Log("oseteru");
                playerinput.SwitchCurrentActionMap("RestArea");
                Debug.Log("�A�N�V�����}�b�v�� 'RestArea' �ɐ؂�ւ��܂����B");
                restArea.Onbutton();
            }
            if(restArea.triggerd == false && restArea.RestCheack == false && playerinput.actions["restArea_intaract"].WasPressedThisFrame())
            {
                Debug.Log("doorselect");
                door_Manager.selectwarp();
            }

        }
        else
        {
            Debug.Log("GameOver");
        }

        

        //animator.SetBool("Attack", airAttack);


    }

    private IEnumerator PerformRoll(float direction)
    {
        isRolling = true;

        gameObject.layer = invincibleLayer;

        // ローリング開始位置
        Vector3 startPos = transform.position;
        // ローリングの移動距離
        float rollDist = Mathf.Abs(_rolling);
        // ローリングの目標位置
        Vector3 targetPos = startPos + new Vector3(direction * rollDist, 0, 0);

        // 現在の移動速度を取得
        float currentMoveSpeed = Mathf.Abs(rb.linearVelocity.x);

        // ローリング速度の決定
        float effectiveSpeed;

        if (currentMoveSpeed < movementThreshold)
        {
            effectiveSpeed = stopRollSpeed;
        }
        else if (playerinput.actions["Sprint"].IsPressed())
        {
            effectiveSpeed = dashRollSpeed;
        }
        else
        {
            effectiveSpeed = walkRollSpeed;
        }

        // ローリングの所要時間
        float duration = rollDist / effectiveSpeed;


        float elapsed = 0f;
        Vector3 rollDirection = new Vector3(direction, 0, 0); // X軸方向の移動

        while (elapsed < duration)
        {
            // 衝突判定を行いながら進行
            RaycastHit hit;
            Vector3 newPos = Vector3.Lerp(startPos, targetPos, elapsed / duration);

            // 前方に障害物がある場合、ローリングを停止
            int wallMask = LayerMask.GetMask("wall");
            if (Physics.Raycast(newPos, rollDirection, out hit, 0.5f, wallMask)) // 衝突判定距離を調整
            {
                // 衝突した場合、ローリングを停止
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

        StartCoroutine(DelayReturnLayer(extraInvincibleTime));
    }

    private IEnumerator DelayReturnLayer(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.layer = normalLayer;
    }

    private IEnumerator HealRoutine()  //　回復
    {
        isHealing = true;
        currentHealCount++;

        Debug.Log($"回復開始 {currentHealCount}/{maxHealCount} 回目");

        //Attack入力を無効化
        playerinput.actions["Attack"].Disable();

        if (healEffect != null)
        {
            healEffect.Play();
        }

        float waitTime = healEffect != null ? healEffect.main.duration : healDuration;
        float elaped = 0f;
        while (elaped < waitTime)
        {
            if (!isHealing)
            {
                yield break;  // キャンセルされた
            }
            elaped += Time.deltaTime;
            yield return null;
        }

        if (!isHealing)
        {
            Debug.Log("⚠ 回復が終了間際にキャンセルされました");
            yield break;
        }
        int healAmount = Mathf.RoundToInt(maxhp * 0.4f);
        hp = Mathf.Min(hp + healAmount, maxhp);
        rb.linearVelocity = Vector3.zero;
        UpdateHealCountUI();

        //Attack入力を有効化
        playerinput.actions["Attack"].Enable();

        isHealing = false;
        lastHealTime = Time.time;
    }

    private void UpdateHealCountUI()
    {
        if (healCountText != null)
        {
            int remaining = maxHealCount - currentHealCount;
            healCountText.text = $"H:回復 : {remaining} / {maxHealCount}";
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

    void NormalJump()
    {
        rb.AddForce(Vector3.up * Pjump, ForceMode.Impulse);
        isGround = false;
        spData.Prosess(25);
        animator.SetTrigger("Jump");
    }

    IEnumerator WallJump()
    {
        canWallJump = false;
        isWallJumping = true;
        
        float dir = Mathf.Sign(wallNormalX); // 壁の逆方向へ

        rb.linearVelocity = Vector3.zero; // 速度リセット
        yield return null;

        Vector3 jumpVec = new Vector3(dir * wallJumpX, wallJumpY, 0);　// 斜め上へジャンプ

        rb.AddForce(jumpVec, ForceMode.Impulse);
        spData.Prosess(25);
        animator.SetTrigger("Jump");
        yield return new WaitForSeconds(0.15f);
        isWallJumping = false;
        yield return new WaitForSeconds(wallJumpCooltime);　// 連打防止
        canWallJump = true;
    }


    void selectSE()
    {
        audioSource.PlayOneShot(select);
    }

    public void CancelHeal()
    {
        if (!isHealing) return;

        Debug.Log("回復キャンセル");

        // エフェクト停止
        if (healEffect != null)
        {
            healEffect.Stop();
        }

        // 回復回数を元に戻す
        currentHealCount--;
        UpdateHealCountUI();

        isHealing = false;
        playerinput.actions["Attack"].Enable();
    }

    

    public void ResetHealCount()
    {
        currentHealCount = 0;
        UpdateHealCountUI();
    }

}
