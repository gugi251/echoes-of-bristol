using UnityEngine;

public class AmbientAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip ambientClip;
    [Range(0f, 1f)]
    public float volume = 0.4f;

    void Start()
    {
        if (audioSource && ambientClip)
        {
            audioSource.clip = ambientClip;
            audioSource.loop = true;
            audioSource.volume = volume;
            audioSource.Play();
        }
    }
}