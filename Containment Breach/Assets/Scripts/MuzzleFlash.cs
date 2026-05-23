using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MuzzleFlash : MonoBehaviour

{
    SpriteRenderer rend;
    SentryGun sentryGun;

    // Start is called before the first frame update
    void Start()
    {
        sentryGun = GameObject.FindGameObjectWithTag("SentryGun").GetComponent<SentryGun>();
        rend = this.gameObject.GetComponent<SpriteRenderer>();
        rend.enabled = !rend.enabled;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) && sentryGun.gunWarmedUp == true && sentryGun.warmingUp != true)
        {
            rend.enabled = rend.enabled;
            rend.enabled = !rend.enabled;
        }
        else
        rend.enabled = false;
    }
}
