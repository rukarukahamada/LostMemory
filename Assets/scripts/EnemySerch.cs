using UnityEngine;

public class EnemySerch : MonoBehaviour
{
    [SerializeField] float angle = 45f;
    [SerializeField] float maxDi = 5f;
    [SerializeField] float rortetTime;

    bool serch, hunt;
    float loseSerchTime = 0;
  
    GameObject targetObj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (hunt && !serch) 
        {
            loseSerchTime += Time.deltaTime;
            if(loseSerchTime > 5)
            {
                loseSerchTime = 0;
                hunt = false;
            }
        }
        if (hunt)
        {
            if (Vector3.Dot((targetObj.transform.position - transform.position).normalized, transform.forward) < 0)
            {

            }
            else
                Debug.Log("mae");
        }
    }

    private void FixedUpdate()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            targetObj = other.gameObject;

            var selfPos=transform.position; 
            var target = other.transform.position;
            var selfDir = transform.forward;

            var targetDir = target - selfPos;
            var targetDis = targetDir.magnitude;

            var cosHalf = Mathf.Cos(angle / 2 * Mathf.Deg2Rad);

            var innerProduct = Vector2.Dot(selfDir, targetDir.normalized);

            if (innerProduct > cosHalf && targetDis < maxDi)
            {
                serch = true;
                hunt = true;
            }
            else 
                serch = false;
        }
    }
}
