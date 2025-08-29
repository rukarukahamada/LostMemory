using UnityEngine;

public class Smoke : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ParticleSystem par=GetComponent<ParticleSystem>();
        par.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
