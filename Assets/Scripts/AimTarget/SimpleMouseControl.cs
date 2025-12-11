using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMouseControl : MonoBehaviour
{
    public static bool isFocused;
    void Start()
    {
        OnApplicationFocus(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnApplicationFocus(false);

        }
        else if (Input.anyKeyDown)
        {
            OnApplicationFocus(true);
        }

    }

    void OnApplicationFocus(bool focus)
    {
        isFocused = focus;
        if (isFocused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
