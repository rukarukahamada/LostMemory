using UnityEngine;

public class BossSpawn : MonoBehaviour
{
    public GameObject bossObject;     // ★ プレハブではなく、シーン上の非アクティブなボス
    public GameObject bossHP_UI;      // BossHP の UIパネル
    public BossHP bossHP;             // BossHP スクリプト
    public GameObject invisibleWall;  // 移動制限の壁

    private bool spawned = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (spawned) return;

        if (invisibleWall != null)
            invisibleWall.SetActive(true);

        spawned = true;

        // ★ ここ変更：ボスをアクティブ化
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
            Debug.Log("ボスAI 有効化！");
        }

        // BossHP UI を表示
        bossHP_UI.SetActive(true);

        Debug.Log("ボス出現 & HPバー連動準備完了");

        hpManager.OnBossDead += () =>
        {
            if (invisibleWall != null)
                invisibleWall.SetActive(false);
        };
    }

    public void ResetBoss()
    {
        spawned = false;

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

        Debug.Log("ボススポーン & HP 状態を完全リセット");
    }
}

