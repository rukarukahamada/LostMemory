using UnityEngine;

public class OneWayGround : MonoBehaviour
{
    private Collider platformCollider;

    void Start()
    {
        platformCollider = GetComponent<Collider>();
    }

    void Update()
    {
        // ヒント：Transform.Findなどでプレイヤーの足元の座標を取得するとより正確です
        GameObject player = GameObject.FindWithTag("Player");

        if (player == null) return;
        Debug.Log("surinuke");
        // プレイヤーの足元が床の表面より下にあるか判定
        // 0.5fは床の厚みの半分（サイズに合わせて調整してください）
        float platformTop = transform.position.y + (transform.localScale.y * 0.5f);
        float playerBottom = player.transform.position.y;

        // プレイヤーが床より下にいたら当たり判定を消す、上にいたら出す
        platformCollider.enabled = (playerBottom > platformTop);
    }
}
