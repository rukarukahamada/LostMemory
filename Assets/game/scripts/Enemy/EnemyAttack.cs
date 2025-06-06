using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    Enemy emsc;
    PlayerControler plsc;
    float timer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject par = transform.parent.gameObject;
        emsc = par.GetComponent<Enemy>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > emsc.areaTimer) 
        {
            timer = 0;
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            plsc = collision.GetComponent<PlayerControler>();
            plsc.hp -= emsc.damage;
            timer = 0;
            gameObject.SetActive(false);
        }
    }
}
