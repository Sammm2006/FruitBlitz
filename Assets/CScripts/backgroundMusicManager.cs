using UnityEngine;

public class backgroundMusicManager : MonoBehaviour
{
    public AudioClip[] audioClips;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int randomIndex = Random.Range(0, audioClips.Length);
        AudioSource audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClips[randomIndex];
        audioSource.Play();
    }
}
