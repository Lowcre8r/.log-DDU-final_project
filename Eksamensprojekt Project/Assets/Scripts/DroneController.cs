using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Alteruna;
using Alteruna.Trinity;  // For ITransportStreamReader

public class DroneController : MonoBehaviour
{
    public float speed = 5f;
    public float verticalSpeed = 0f;
    public float speedChange = 2f;
    public float maxSpeed = 20f;
    public float minSpeed = 0f;
    public float maxVerticalSpeed = 10f;
    public float minVerticalSpeed = -10f;
    public float rotationSpeed = 10f;

    private Vector3 moveDirection = Vector3.zero;
    private Vector3 verticalDirection = Vector3.zero;

    public TextMeshProUGUI speedText;
    public TextMeshProUGUI verticalSpeedText;

    private Multiplayer multiplayer;

    private void Start()
    {
        multiplayer = Multiplayer.Instance;
        multiplayer.RegisterRemoteProcedure("SyncDroneMovement", SyncDroneMovement);
    }

    private void Update()
    {
        transform.position += (moveDirection * speed + verticalDirection * verticalSpeed) * Time.deltaTime;
        transform.position += transform.up * verticalSpeed * Time.deltaTime;
        UpdateSpeedDisplay();
    }

    public void Move(DroneButton.ButtonType type)
    {
        switch (type)
        {
            case DroneButton.ButtonType.Forward:
                speed = Mathf.Min(speed + speedChange, maxSpeed);
                moveDirection = transform.forward;
                break;
            case DroneButton.ButtonType.Backward:
                speed = Mathf.Max(speed - speedChange, minSpeed);
                break;
            case DroneButton.ButtonType.Left:
                RotateDrone(-10f);
                break;
            case DroneButton.ButtonType.Right:
                RotateDrone(10f);
                break;
            case DroneButton.ButtonType.Up:
                verticalSpeed = Mathf.Min(verticalSpeed + speedChange, maxVerticalSpeed);
                verticalDirection = Vector3.up;
                break;
            case DroneButton.ButtonType.Down:
                verticalSpeed = Mathf.Max(verticalSpeed - speedChange, minVerticalSpeed);
                break;
        }

        // Build and send the RPC parameters
        var p = new ProcedureParameters();
        p.Set("speed", speed);
        p.Set("verticalSpeed", verticalSpeed);
        p.Set("posX", transform.position.x);
        p.Set("posY", transform.position.y);
        p.Set("posZ", transform.position.z);
        p.Set("rotX", transform.rotation.eulerAngles.x);
        p.Set("rotY", transform.rotation.eulerAngles.y);
        p.Set("rotZ", transform.rotation.eulerAngles.z);

        multiplayer.InvokeRemoteProcedure("SyncDroneMovement", UserId.AllInclusive, p);
    }

    private void RotateDrone(float angle)
    {
        StartCoroutine(SmoothRotate(Quaternion.Euler(0, transform.eulerAngles.y + angle, 0)));
    }

    private IEnumerator SmoothRotate(Quaternion target)
    {
        float t = 0f;
        Quaternion start = transform.rotation;
        while (t < 1f)
        {
            transform.rotation = Quaternion.Slerp(start, target, t);
            t += Time.deltaTime * rotationSpeed;
            yield return null;
        }
        transform.rotation = target;
    }

    private void UpdateSpeedDisplay()
    {
        if (speedText != null)
            speedText.text = $"Speed: {speed:F1} m/s";
        if (verticalSpeedText != null)
            verticalSpeedText.text = $"Vertical: {verticalSpeed:F1} m/s";
    }
    private void SyncDroneMovement(ushort fromUser, ProcedureParameters parameters, uint callId, ITransportStreamReader reader)
    {
        speed = parameters.Get("speed", speed);
        verticalSpeed = parameters.Get("verticalSpeed", verticalSpeed);

        float x = parameters.Get("posX", transform.position.x);
        float y = parameters.Get("posY", transform.position.y);
        float z = parameters.Get("posZ", transform.position.z);
        float rx = parameters.Get("rotX", transform.rotation.eulerAngles.x);
        float ry = parameters.Get("rotY", transform.rotation.eulerAngles.y);
        float rz = parameters.Get("rotZ", transform.rotation.eulerAngles.z);

        transform.position = new Vector3(x, y, z);
        transform.rotation = Quaternion.Euler(rx, ry, rz);

        UpdateSpeedDisplay();
    }
}
