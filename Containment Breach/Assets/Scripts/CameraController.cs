using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour

{
    bool moveCameraUp = false;
    bool moveCameraDown = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if ((moveCameraUp == true) && (Camera.main.transform.position.y <= 16.99f))
        {
            Camera.main.transform.position = Camera.main.transform.position + new Vector3(0, 0.0075f, 0);

            if (Camera.main.transform.position.y >= 16.99f)
            {
                moveCameraUp = false;
            }
        }

        if ((moveCameraDown == true) && (Camera.main.transform.position.y >= -0.02f))
        {
            Camera.main.transform.position = Camera.main.transform.position + new Vector3(0, -0.0075f, 0);

            if (Camera.main.transform.position.y <= -0.02f)
            {
                moveCameraDown = false;
            }
        }
    }

    public void MoveCameraUp()
    {
        moveCameraUp = true;
    }

    public void MoveCameraDown()
    {
        moveCameraDown = true;
    }
}
