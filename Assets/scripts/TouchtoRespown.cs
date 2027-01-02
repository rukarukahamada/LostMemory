using UnityEngine;

public class TouchtoRespown : MonoBehaviour
{
    GameObject[] SpownPosition;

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
