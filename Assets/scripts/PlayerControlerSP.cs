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
    float rollDuration = 0.2f;
    float rollCooldown = 0.5f;
    public bool isGround;
    private bool isRolling = false;
    private float lastRollTime = -Mathf.Infinity;
    Rigidbody rb;
    PlayerInput playerinput;
    public Player_SP_Manager player_SP_Manager;//
    

    

    private void Start()
    {
        playerinput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        player_SP_Manager = GetComponent<Player_SP_Manager>();//
    }

    private void Update()
    {
        
        if (hp > 0)
        {
            if (isRolling) return;

            Vector2 move = playerinput.actions["Move"].ReadValue<Vector2>();
            bool isDashing = isGround && playerinput.actions["Sprint"].IsPressed();
            float currentSpeed = Pspeed;

            if (isDashing)
            {
                currentSpeed *= Dspeed;
            }
            else if (!isGround)
            {
                currentSpeed *= airSpeed;
            }


            Vector3 velocity = rb.linearVelocity;
            velocity.x = move.x * currentSpeed;
            rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, 0);

            // ジャンプ処理
            if (isGround && playerinput.actions["Jump"].WasPressedThisFrame() && player_SP_Manager.SP > 0)
            {
                rb.AddForce(Vector3.up * Pjump, ForceMode.Impulse);
                isGround = false;
                player_SP_Manager.SP -= 25f;//
            }

            // ローリング
            if (isGround && playerinput.actions["Roll"].WasPressedThisFrame() && Time.time - lastRollTime > rollCooldown)
            {
                float direction = Mathf.Sign(transform.localScale.x);
                StartCoroutine(PerformRoll(direction));
                lastRollTime = Time.time;
                player_SP_Manager.SP -= 50f;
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
