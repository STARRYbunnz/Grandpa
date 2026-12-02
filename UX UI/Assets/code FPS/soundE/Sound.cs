using UnityEngine;

public class Sound : MonoBehaviour
{
    public AudioClip music;
    public float volume = 0.7f;

    private AudioSource source;

    void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.clip = music;
        source.volume = volume;
        source.loop = true;
        source.Play();
    }
}