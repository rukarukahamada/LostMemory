using UnityEngine;

public class bgmChangePoint : MonoBehaviour
{
    Rigidbody rb;

    

    public bgmManager BgmManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();


    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            

            bgmManager.bgmCount++;

            bgmManager.bgmChack=true;

            this.gameObject.SetActive(false);
        }
    }
}
