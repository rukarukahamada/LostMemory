using Unity.VisualScripting;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;

public class SEMenu : MonoBehaviour
{
    public AudioClip select;

    public AudioClip change;

    AudioSource audioSource;

    private void Start()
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
}
