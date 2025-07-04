using Unity.VisualScripting;
using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    [SerializeField] Collider coll;
    [SerializeField] PlayerAttack pacs;

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        coll.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("aaa");
        }
    }
}
