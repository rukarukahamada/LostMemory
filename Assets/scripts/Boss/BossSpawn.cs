using UnityEngine;

public class BossSpawn : MonoBehaviour
{
    public GameObject bossObject;     // ★ プレハブではなく、シーン上の非アクティブなボス
    public GameObject bossHP_UI;      // BossHP の UIパネル
    public BossHP bossHP;             // BossHP スクリプト
    public GameObject invisibleWall;  // 移動制限の壁
    Vector3 StartPos;
    Quaternion StartRot;

    private bool spawned = false;

    private void Awake()
    {
        StartPos = bossObject.transform.position;
        StartRot = bossObject.transform.rotation;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (spawned) return;

        if (invisibleWall != null)
            invisibleWall.SetActive(true);

        spawned = true;

        // ★ ここ変更：ボスをアクティブ化
        bossObject.transform.position = StartPos;
        bossObject.transform.rotation = StartRot;
        bossObject.SetActive(true);

        // Enemy_HP_Manager を取得
        Enemy_HP_Manager hpManager = bossObject.GetComponent<Enemy_HP_Manager>();

        // BossHP と連動
        hpManager.bossHPBar = bossHP;
        bossHP.hpManager = hpManager;

        // ★ AI 起動（非アクティブだと Start が走らないため）
        Enemy ai = bossObject.GetComponent<Enemy>();
        if (ai != null)
        {
            ai.enabled = true;
        }

        // BossHP UI を表示
        bossHP_UI.SetActive(true);

        hpManager.OnBossDead += () =>
        {
            if (invisibleWall != null)
                invisibleWall.SetActive(false);
                gameObject.SetActive(false);
        };
    }

    public void ResetBoss()
    {
        spawned = false;

        bossObject.transform.position = StartPos;
        bossObject.transform.rotation= StartRot;

        Enemy_HP_Manager hpManager = bossObject.GetComponent<Enemy_HP_Manager>();
        if (hpManager != null)
        {
            hpManager.ResetHP();
        }

        if (bossObject != null)
            bossObject.SetActive(false);

        if (bossHP_UI != null)
            bossHP_UI.SetActive(false);

        if (invisibleWall != null)
            invisibleWall.SetActive(false);
    }
}

