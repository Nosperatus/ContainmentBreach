using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BgAudioManager : MonoBehaviour
{

    public AudioSource myBgSource;

    public AudioClip gatlingWarmUp;
    public AudioClip gatlingFiring;
    public AudioClip gatlingCooldown;


    // Start is called before the first frame update
    void Start()
    {
        myBgSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void GatlingWarmUp()
    {
        myBgSource.Stop();
        myBgSource.PlayOneShot(gatlingWarmUp, 1f);
    }

    public void GatlingFiring()
    {

        myBgSource.clip = gatlingFiring;
        if(!myBgSource.isPlaying) myBgSource.Play();
    }

    public void GatlingCooldown()
    {
        myBgSource.clip = gatlingCooldown;
        if (!myBgSource.isPlaying) myBgSource.Play();
    }

    public void StopPlaying()
    {
        myBgSource.Stop();
    }
}
