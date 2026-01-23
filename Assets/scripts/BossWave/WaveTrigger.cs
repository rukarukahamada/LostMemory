using UnityEngine;

public class WaveTrigger : MonoBehaviour
{
    public WaveController waveController;
    public Transform player;
    public float endDistance = 30f;

    private bool waveActive = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !waveActive)
        {
            waveController.StartWave();
            waveActive = true;
        }
    }

    void Update()
    {
        if (!waveActive) return;

        float distance = Vector3.Distance(player.position, transform.position);
        if (distance > endDistance)
        {
            waveController.EndWave();
            waveActive = false;
        }
    }
}
