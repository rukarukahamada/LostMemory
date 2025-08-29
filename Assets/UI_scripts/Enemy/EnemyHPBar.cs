using UnityEngine;
using UnityEngine.UI;

public class EnemyHPBar : MonoBehaviour
{

    public Transform anchor;

    public Vector3 offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    private void OnEnable()
    {
        if (HPBarManager.Instance != null)
        {
            HPBarManager.Instance.RegisterBar(this);
        }     
    }

    private void OnDisable()
    {
        if (HPBarManager.Instance != null)
        {
            HPBarManager.Instance.UnregisterBar(this);
        }
    }

    private void LateUpdate()
    {
        if (anchor != null)
        {
            transform.position = anchor.position + offset;

            transform.forward = Camera.main.transform.forward;
        }
    }

}
