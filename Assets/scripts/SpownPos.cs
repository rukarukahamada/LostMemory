using UnityEngine;

public class SpownPos : MonoBehaviour
{
    public GameObject spownTarget;
    public string enemyName;


    public void Death()
    {
        if (spownTarget != null)
            Destroy(spownTarget);
    }

    public void RespownEnemy()
    {
        GameObject spown = (GameObject)Resources.Load(enemyName);
        GameObject enemy = Instantiate(spown, transform.position, Quaternion.Euler(0, 90, 0));
        enemy.name = enemyName;
        Destroy(gameObject);
    }
}
