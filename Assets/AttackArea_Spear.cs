using UnityEngine;

public class AttackArea_Spear : MonoBehaviour
{
    Enemy_Spear emsc;
    PlayerControler plsc;
    float timer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject par = transform.parent.gameObject;
        emsc = par.GetComponent<Enemy_Spear>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > emsc.areaTimer)
        {
            timer = 0;
            gameObject.SetActive(false);
            emsc.attack = false;
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            emsc.attack = false;
            plsc = collision.GetComponent<PlayerControler>();
            plsc.hp -= emsc.damage;
            timer = 0;
            gameObject.SetActive(false);
            Debug.Log("hit");
        }
    }
}