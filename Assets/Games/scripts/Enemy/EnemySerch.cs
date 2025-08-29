using UnityEngine;
using UnityEngine.UIElements;

public class EnemySerch : MonoBehaviour
{
    Enemy emsc;

    private void Start()
    {
        GameObject par = transform.parent.gameObject;
        emsc = par.GetComponent<Enemy>();
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            emsc.targetObj = other.gameObject;
            emsc.Serch();
        }
    }
}
