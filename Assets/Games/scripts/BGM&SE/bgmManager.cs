using UnityEngine;
using UnityEngine.SceneManagement;

public class bgmManager : MonoBehaviour
{
    public AudioClip[] sounds;

    public AudioSource audioSource;

    public static int bgmCount = 0;
    public static bool bgmChack = false;


    //AudioClip‚ÌLoadType‚ğStreaming‚É‚µ‚È‚¢‚ÆBGM•ÏX‚ÉŒÅ‚Ü‚é


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }
 

    // Update is called once per frame
    void Update()
    {
        if(bgmChack==true)
        {
            bgmChack = false;


            audioSource.Stop();
            audioSource.clip = sounds[bgmCount];
            audioSource.Play();
        }
    }

    

}
