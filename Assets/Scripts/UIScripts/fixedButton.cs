using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class fixedButton : MonoBehaviour
{
    [SerializeField] private float width = 100f;
    [SerializeField] private float height = 40f;
    [SerializeField] private float updown = 3f;
    [SerializeField] private float leftright = 25f;

    // Delegate for the event
    public delegate void SendObjNow();
    // Static event to notify listeners
    public static event SendObjNow sendInitiate;

    void OnGUI()
    {
        // Calculate button position
        Rect buttonRect = new Rect(
            Screen.width - (leftright * 5),
            Screen.height * (updown / 50f),
            width,
            height
        );

        if (GUI.Button(buttonRect, "Send robots"))
        {
            ButtonPressed();
        }
    }

    void ButtonPressed()
    {
        // Invoke the event safely
        sendInitiate?.Invoke();
    }
}
