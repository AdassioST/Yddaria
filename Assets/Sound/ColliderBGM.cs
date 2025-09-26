using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderBGM : MonoBehaviour
{
    public AudioSource source;

    [SerializeField] private float fadeSpeed, maxVolume;

    private void Start()
    {
        source = GetComponent<AudioSource>();
        source.volume = 0f;
    }

    public IEnumerator Fade(bool fadeIn, AudioSource source, float duration, float targetVolume)
    {
        if(!fadeIn)
        {
            double lengthOfSource = (double)source.clip.samples / source.clip.frequency;
            yield return new WaitForSecondsRealtime((float)(lengthOfSource - duration));
        }

        float time = 0f;
        float startVol = source.volume;

        while (time < duration)
        {
            time += Time.deltaTime;
            source.volume = Mathf.Lerp(startVol, targetVolume, time / duration);
            yield return null;
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "Player" && !source.isPlaying)
        {
            source.Play();
            StartCoroutine(Fade(true, source, fadeSpeed, maxVolume));

        }
    }

}