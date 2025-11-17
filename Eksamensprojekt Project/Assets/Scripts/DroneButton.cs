using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneButton : MonoBehaviour
{
    public enum ButtonType { Forward, Backward, Left, Right, Up, Down }
    public ButtonType buttonType;
    public DroneController drone;

    public void OnMouseDown()
    {
      Debug.Log("Button Pressed: " + buttonType);
        if (drone != null)
        {
          drone.Move(buttonType);
        }
            else
    {
        Debug.LogError("Drone reference is missing on button: " + gameObject.name);
    }
    }
}

