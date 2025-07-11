using UnityEngine;

public class Billboard : MonoBehaviour  //HPÉoÅ[îΩì]ëŒçÙ
{
    private Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void LateUpdate()
    {
       
        if (cam != null)
        {
            transform.forward = cam.transform.forward;
        }
            
    }
}
