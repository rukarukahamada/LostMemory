using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using System;
using UnityEngine.Audio;
using static Player_SP_Manager;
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
    
   
    float duration;
    float rollCooldown = 0.5f;
    public bool isGround;
    private bool isRolling = false;
    private int normalLayer;
    private int invincibleLayer;
    private float lastRollTime = -Mathf.Infinity;
    public Rigidbody rb;//
    [SerializeField] PlayerInput playerinput;

    [SerializeField] private Player_SP_Manager playersp;//
    
    private ExampleModel model;

    [Header("SP")]
    public float SP;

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




    private void Start()
    {
        startTime();

        audioSource = GetComponent<AudioSource>();

        animator = GetComponent<Animator>();

        model = new ExampleModel(gameObject);

        UpdateHealCountUI();

    }
    private async Task startTime()
    {
        await UniTask.Yield(PlayerLoopTiming.Update);
        await UniTask.Yield(PlayerLoopTiming.Update);
        rb = GetComponent<Rigidbody>();
        normalLayer = LayerMask.NameToLayer("Player");
        invincibleLayer = LayerMask.NameToLayer("Invincible");
    }

    public void StartInvincibility(float duration)
    {
        StartCoroutine(InvincibilityCoroutine(duration));
    }
    private IEnumerator InvincibilityCoroutine(float duration)
    {
        gameObject.layer = invincibleLayer;
        yield return new WaitForSeconds(duration);
        gameObject.layer = normalLayer;
    }


    private void Update()
    {
        
        bool isMoving = rb.linearVelocity.magnitude > movementThreshold;//


        SP = model.Num;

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
            if (!isRolling)
            {
                Vector2 move = playerinput.actions["Move"].ReadValue<Vector2>();
                bool isDashing = isGround && playerinput.actions["Sprint"].IsPressed() && isMoving == true && model.Num >= 0;//
                float currentSpeed = Pspeed;

                if (isDashing)
                {
                    currentSpeed *= Dspeed;

                    model.Decrement(0.04f);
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
                velocity.x = move.x * currentSpeed;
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

            // ジャンプ開始
            if (!isHealing && isGround && playerinput.actions["Jump"].WasPressedThisFrame() && model.Num >= 0)
            {
                rb.AddForce(Vector3.up * Pjump, ForceMode.Impulse);
                isGround = false;
                model.Decrement(25);//

                animator.SetTrigger("Jump");
            }

            // ローリング
            if (!isHealing && isGround && playerinput.actions["Roll"].WasPressedThisFrame() && Time.time - lastRollTime > rollCooldown && model.Num >= 0)
            {
                animator.SetTrigger("Roll");
                StartInvincibility(duration);
                float direction = Mathf.Sign(transform.localScale.x);
                StartCoroutine(PerformRoll(direction));
                lastRollTime = Time.time;
                model.Decrement(50);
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

        Vector3 startPos = transform.position;
        float rollDist = Mathf.Abs(_rolling); // �v���C���[2�l���̋����i�X�P�[���~2�j
        Vector3 targetPos = startPos + new Vector3(direction * rollDist, 0, 0);

        // ���݂̑��x���擾
        float currentMoveSpeed = Mathf.Abs(rb.linearVelocity.x);

        // �ړ����x���x������ƈُ�ɒ����Ȃ�̂�h��
        float effectiveSpeed;

        if(currentMoveSpeed < movementThreshold)
        {
            effectiveSpeed = stopRollSpeed;
        }

        else if (playerinput.actions["Sprint"].IsPressed())
        {
            effectiveSpeed = dashRollSpeed;
        }
        else
        {
            // ������
            effectiveSpeed = walkRollSpeed;
        }
      

        // ���� �� ���x �œ��쎞�Ԃ�����
        float duration = rollDist / effectiveSpeed;

        StartInvincibility(duration);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            Vector3 newPos = Vector3.Lerp(startPos, targetPos, t);
            rb.MovePosition(new Vector3(newPos.x, rb.position.y, rb.position.z)); // Y��Z�͌Œ�
            elapsed += Time.deltaTime;
            yield return null;
        }

        rb.MovePosition(new Vector3(targetPos.x, rb.position.y, rb.position.z));
        isRolling = false;
    }

    private IEnumerator HealRoutine()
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
        yield return new WaitForSeconds(waitTime);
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
            healCountText.text = $"回復残り : {remaining} / {maxHealCount}";
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }
    void selectSE()
    {
        audioSource.PlayOneShot(select);
    }



}
