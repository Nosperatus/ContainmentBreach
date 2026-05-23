using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairScript : MonoBehaviour
{
    private SpriteRenderer rend;
    public Sprite gunsOff, gunsOn;

    // Start is called before the first frame update

    void Awake()
    {
        Cursor.visible = false;
    }

    void Start()
    {
        rend = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mouseCursorPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = mouseCursorPos;

        if (Camera.main.transform.position.y >= 15f)
        {
            rend.sprite = gunsOn;
        }

        else
        {
            rend.sprite = gunsOff;
        }
    }
}
