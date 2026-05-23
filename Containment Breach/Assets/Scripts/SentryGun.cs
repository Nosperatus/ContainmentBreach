using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SentryGun : MonoBehaviour
{
    BgAudioManager bgAudioManager;
    public ProjectileBehavior ProjectilePrefab;
    public Transform LaunchOffset;
    public Transform LaunchOffset2;
    public Transform LaunchOffset3;
    public float interval = 0.1f;
    float nextShot = 0.0f;
    int bulletCounter = 0;
    MuzzleFlash muzzleFlash;
    public bool gunWarmedUp = false;
    public bool warmingUp = false;

    // Start is called before the first frame update
    void Start()
    {
        muzzleFlash = GameObject.FindGameObjectWithTag("MuzzleFlash").GetComponent<MuzzleFlash>();
        bgAudioManager = GameObject.FindGameObjectWithTag("BgAudioManager").GetComponent<BgAudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && warmingUp == false)
        {
            warmingUp = true;
            bgAudioManager.GatlingWarmUp();
            Invoke("GunWarmUp", 0.732f);
        }

        if (Input.GetMouseButtonUp(0))
        {
            gunWarmedUp = false;
            bgAudioManager.StopPlaying();
            bgAudioManager.GatlingCooldown();
        }

        if ((Input.GetMouseButton(0)) && (gunWarmedUp == true) && warmingUp != true)
        {
            bgAudioManager.GatlingFiring();

            if (bulletCounter == 0)
            {
                if (Time.time >= nextShot)
                {
                    nextShot = Time.time + interval;
                    Instantiate(ProjectilePrefab, LaunchOffset.position, transform.rotation);;
                    bulletCounter += 1;
                }
            }
            if (bulletCounter == 1)
            {
                if (Time.time >= nextShot)
                {
                    nextShot = Time.time + interval;
                    Instantiate(ProjectilePrefab, LaunchOffset2.position, transform.rotation);
                    bulletCounter += 1;
                }
            }
            if (bulletCounter == 2)
            {
                if (Time.time >= nextShot)
                {
                    nextShot = Time.time + interval;
                    Instantiate(ProjectilePrefab, LaunchOffset3.position, transform.rotation);
                    bulletCounter = 0;
                }
            }
        }
    }

    private void GunWarmUp()
    {
        gunWarmedUp = true;
        warmingUp = false;
    }
}
