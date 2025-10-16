using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayMusic()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (!audioSource.isPlaying)
            audioSource.Play();
    }

}
