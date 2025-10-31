using Unity.VisualScripting;
using UnityEngine;

public class SEManager : MonoBehaviour
{

    public AudioClip select;

    public AudioClip change;

    AudioSource audioSource;

    public static SEManager Instance
    {
        get; private set;
    }


    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
    }

    public void SettingSelectSE()
    {
        audioSource.PlayOneShot(select);
    }
    public void SettingChangeSE()
    {
        audioSource.PlayOneShot(change);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
