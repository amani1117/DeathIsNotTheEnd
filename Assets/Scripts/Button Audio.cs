using UnityEngine;

public class ButtonAudio: MonoBehaviour
{
     public AudioSource audioSource;

    public void PlayClick()
    {
        audioSource.Play();
    }
}
