using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerControlerSP : MonoBehaviour
{
    [SerializeField] public int hp;
    [SerializeField] float Pspeed = 10.0f;
    [SerializeField] float Dspeed = 1.5f;
    [SerializeField] float Pjump = 5.0f;
    [SerializeField] float airSpeed = 0.5f;
    [SerializeField] float _rolling = 2f;
    float rollDuration = 0.5f;
    float rollCooldown = 0.5f;
    public bool isGround;
    private bool isRolling = false;
    private int normalLayer;
    private int invincibleLayer;
    private float lastRollTime = -Mathf.Infinity;
    public Rigidbody rb;//
    PlayerInput playerinput;

    [SerializeField] private Player_SP_Manager_704 playersp;//
    public float movementThreshold = 0.01f; // これ以下の速度は「止まっている」と見なす//
    public bool SPchange = false;/////


    private void Start()
    {
        playerinput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        normalLayer = LayerMask.NameToLayer("Player");
        invincibleLayer = LayerMask.NameToLayer("Invincible");
    }

    public void StartInvincibility()
    {
        StartCoroutine(InvincibilityCoroutine());
    }
    private IEnumerator InvincibilityCoroutine()
    {
        gameObject.layer = invincibleLayer;
        yield return new WaitForSeconds(rollDuration);
        gameObject.layer = normalLayer;
    }


    private void Update()
    {

        bool isMoving = rb.linearVelocity.magnitude > movementThreshold;//

        


        if (hp > 0)
        {
            //if (isRolling) return;

            Vector2 move = playerinput.actions["Move"].ReadValue<Vector2>();
            bool isDashing = isGround && playerinput.actions["Sprint"].IsPressed() && isMoving == true && playersp.SP >= 0;//
            float currentSpeed = Pspeed;

            if (isDashing)
            {
                currentSpeed *= Dspeed;
                playersp.SP -= 0.04f;//
                SPchange = true;//////
            }
            else if (!isGround)
            {
                currentSpeed *= airSpeed;
            }


            Vector3 velocity = rb.linearVelocity;
            velocity.x = move.x * currentSpeed;
            rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, 0);

            // ジャンプ処理
            if (isGround && playerinput.actions["Jump"].WasPressedThisFrame() && playersp.SP >= 0)
            {
                rb.AddForce(Vector3.up * Pjump, ForceMode.Impulse);
                isGround = false;
                playersp.SP -= 25;//
                SPchange=true;//////

            }

            // ローリング
            if (isGround && playerinput.actions["Roll"].WasPressedThisFrame() && Time.time - lastRollTime > rollCooldown && playersp.SP >= 0)
            {
                StartInvincibility();
                float direction = Mathf.Sign(transform.localScale.x);
                StartCoroutine(PerformRoll(direction));
                lastRollTime = Time.time;
                playersp.SP -= 50;//
                SPchange = true;/////
            }

            if (move.x > 0)
            {
                transform.localScale = new Vector3(1, transform.localScale.y, transform.localScale.z);
            }
            else if (move.x < 0)
            {
                transform.localScale = new Vector3(-1, transform.localScale.y, transform.localScale.z); // 左向き
            }
        }
        else
        {
            Debug.Log("GameOver");
        }
    }

    private IEnumerator PerformRoll(float direction)
    {
        isRolling = true;

        Vector3 startPos = transform.position;
        float rollDistance = transform.localScale.x * _rolling; // プレイヤー2人分の距離（スケール×2）
        Vector3 targetPos = startPos + new Vector3(direction * Mathf.Abs(rollDistance), 0, 0);

        float elapsed = 0f;

        while (elapsed < rollDuration)
        {
            float t = elapsed / rollDuration;
            Vector3 newPos = Vector3.Lerp(startPos, targetPos, t);
            rb.MovePosition(new Vector3(newPos.x, rb.position.y, rb.position.z)); // YとZは固定
            elapsed += Time.deltaTime;
            yield return null;
        }

        rb.MovePosition(new Vector3(targetPos.x, rb.position.y, rb.position.z));
        isRolling = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }



}
