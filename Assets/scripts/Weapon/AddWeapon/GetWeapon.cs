using UnityEngine;
using System.Collections;

public class GetWeapon : MonoBehaviour
{
    [SerializeField] Animator anim;

    private void OnEnable()
    {
        StartCoroutine(enumerator());
    }

    IEnumerator enumerator()
    {
        yield return new WaitForSeconds(2f);
        gameObject.SetActive(false);
    }
}
