using UnityEngine;
using System.Linq;

public class TouchtoRespown : MonoBehaviour
{
    GameObject[] SpownPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SpownPosition = GameObject.FindGameObjectsWithTag("SpownPosition");
            foreach (GameObject go in SpownPosition)
            {
                SpownPos spown = go.GetComponent<SpownPos>();
                spown.Death();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            foreach (GameObject go in SpownPosition)
            {
                SpownPos spown = go.GetComponent<SpownPos>();
                spown.RespownEnemy();
            }
        }
    }
}
