using UnityEngine;

public class DistanceBasedAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public Transform player;
    public float maxDistance = 5f;
    public float maxVolume = 1f;

    private void Update()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        float volume = Mathf.Clamp01(maxVolume - (distance / maxDistance));
        audioSource.volume = volume;
    }
}
