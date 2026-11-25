using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Tooltip("The speed of camera")]
    public float cameraSpeed = 3f;
    public float sensMouse = 100f;
    public float xRotation, yRotation;

    public Transform orientation;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        //--------KEYBOARD-------//
        Vector3 forward = transform.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0;
        right.Normalize();

        if (Input.GetKey(KeyCode.W))
            transform.position += forward * cameraSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S))
            transform.position -= forward * cameraSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.A))
            transform.position -= right * cameraSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.D))
            transform.position += right * cameraSpeed * Time.deltaTime;


        //-------MOUSE-------//
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensMouse;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensMouse;

        yRotation += mouseX;
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //rotate camera
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        //orientation.rotation = Quaternion.Euler(0, yRotation, 0);

    }
}
