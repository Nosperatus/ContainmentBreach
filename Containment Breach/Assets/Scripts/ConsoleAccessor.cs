using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConsoleAccessor : MonoBehaviour
{
    CameraController cameraController;
    Vector3 homeVector;
    bool playerOnGunTerminal = false;




    // Start is called before the first frame update
    void Start()
    {
        cameraController = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraController>();
        homeVector = new Vector3(0f, -0.02f, -10.0f);
        Camera.main.transform.position = homeVector;
    }

    // Update is called once per frame
    void Update()
    {
        //FIXME - Logic to return camera to home position on right click PLACEHOLDER
        if (Camera.main.transform.position.y >= 16.99f)
        {
            if (Input.GetMouseButtonDown(1))
            {
                cameraController.MoveCameraDown();
            }
        }

        ActivateTerminal();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && CompareTag("Test"))
        {
            playerOnGunTerminal = true;
            Debug.Log("You enterred the trigger");
        }
    }

    private void ActivateTerminal()
    {
        if (playerOnGunTerminal == true)
        {
            if (Input.GetMouseButtonDown(1))
            {
                cameraController.MoveCameraUp();
            }
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            playerOnGunTerminal = false;
            Debug.Log("You exitted the trigger");
        }
    }
}
    

