using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonInteraction : MonoBehaviour
{
    public float interactDistance = 2f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left click
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, interactDistance))
            {
                Debug.Log("hit objekt" + hit.collider.name);
                if (hit.collider.CompareTag("Button"))
                {
                    Debug.Log("Button Clicked: " + hit.collider.name);
                    hit.collider.GetComponent<DroneButton>()?.OnMouseDown();
                }
                 else
                {
                  Debug.Log("No button hit.");
                }
            }
        }
    }
}
