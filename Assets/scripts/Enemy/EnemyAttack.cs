using UnityEngine;

/// <summary>
/// “G‚ÌUŒ‚”»’èŠÇ—ƒNƒ‰ƒX
/// </summary>
public class EnemyAttack : MonoBehaviour
{
    Enemy enemy;
    PlayerController player;
    float timer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject par = transform.parent.gameObject;
        enemy = par.GetComponent<Enemy>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        //ŠÔŒo‰ß‚ÅÁ‚·
        if (timer > enemy.areaTimer) 
        {
            timer = 0;
            gameObject.SetActive(false);
            enemy.attack = false;
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        //UŒ‚‚ª“–‚½‚Á‚½‚çÁ‚·
        if (collision.gameObject.tag == "Player")
        {
            enemy.attack = false;
            player = collision.GetComponent<PlayerController>();
            player.hp -= enemy.damage;
            player.CancelHeal();
            timer = 0;
            gameObject.SetActive(false);
        }
    }
}
