using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
using UnityEditor.Timeline.Actions;
#endif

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
