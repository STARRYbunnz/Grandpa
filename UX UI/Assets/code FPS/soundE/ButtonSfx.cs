using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(AudioSource))]
public class ButtonSfx : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        GetComponent<Button>().onClick.AddListener(PlaySfx);
    }

    private void PlaySfx()
    {
        Debug.Log("Button clicked, clip = " + clickSound);
        if (clickSound != null)
            audioSource.PlayOneShot(clickSound, volume);
    }
}