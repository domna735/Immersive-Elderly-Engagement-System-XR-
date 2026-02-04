using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraController : MonoBehaviour
{
    [SerializeField] float sensitivity = 100f; // Increased default sensitivity

    float xRotation;
    float yRotation;

    float joystickX;
    float joystickY;
    
    public int jc_ind = 0;
    private List<Joycon> joycons;

    private void Start()
    {
        joycons = JoyconManager.Instance.j;
        
    }

    private void Update()
    {
        if (joycons != null && joycons.Count > 0) {
            xRotation -= Input.GetAxis("JoyHorizontal") * Time.deltaTime * sensitivity;
            yRotation += Input.GetAxis("JoyVertical") * Time.deltaTime * sensitivity;
        } else {
            xRotation -= Input.GetAxis("Mouse Y") * Time.deltaTime * sensitivity;
            yRotation += Input.GetAxis("Mouse X") * Time.deltaTime * sensitivity;
        }

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localEulerAngles = new Vector3(xRotation, yRotation, 0);
    }
}