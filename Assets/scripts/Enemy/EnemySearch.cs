using UnityEngine;

/// <summary>
/// Player‚ª‹ß‚­‚É‚¢‚½‚ç’T‚·
/// </summary>
public class EnemySearch : MonoBehaviour
{
    Enemy enemy;

    private void Start()
    {
        GameObject par = transform.parent.gameObject;
        enemy = par.GetComponent<Enemy>();
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            enemy.targetObj = other.gameObject;
            enemy.Search();
        }
    }
}
