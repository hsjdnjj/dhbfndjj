using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioOb : MonoBehaviour
{
    private AudioSource audioSource;
    private AudioSource AudioSource
    {
        get
        {
            if (audioSource == null)
            {

                audioSource = this.transform.GetComponent<AudioSource>();
            }
            return audioSource;
        }
    }

    public void Acitve(AudioClip audioClip , float hideTime)
    {
        this.gameObject.SetActive(true);
        AudioSource.PlayOneShot(audioClip);
        Invoke(nameof(Recycle),hideTime);
    }

    public void Recycle()
    {
        AudioSource.Stop();
        this.gameObject.SetActive(false);
        AudioManager.Instance.AddWaterAudio(this);
    }
}
