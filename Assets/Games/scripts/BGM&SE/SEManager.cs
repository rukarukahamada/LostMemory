using Unity.VisualScripting;
using UnityEngine;

public class SEManager : MonoBehaviour
{

    public AudioClip sound;

    AudioSource audioSource;

    public scenes Scenes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Scenes.SEChack == true)
        {
            
            audioSource.PlayOneShot(sound);
            Debug.Log("ƒsƒRƒb");
            
            Scenes.SEChack = false;
        }

    }
}
