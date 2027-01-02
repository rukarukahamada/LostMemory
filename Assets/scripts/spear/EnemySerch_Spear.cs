using UnityEngine;
using UnityEngine.UIElements;

public class EnemySerch_Spear : MonoBehaviour
{
    [SerializeField]
    Enemy_Spear emsc;

    private void Start()
    {
        GameObject par = transform.parent.gameObject;
        emsc = par.GetComponent<Enemy_Spear>();
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            emsc.targetObj = other.gameObject;
            emsc.Search();
        }
    }
}

