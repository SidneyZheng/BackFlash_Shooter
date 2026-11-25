using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Tooltip("The speed of camera")]
    public float cameraSpeed = 3f;
    public float sensMouse = 100f;
    public float xRotation, yRotation;

    public Transform playerCamera;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {

        //-------MOUSE-------//
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensMouse;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensMouse;


        yRotation += mouseX;
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);


        //rotate camera
        transform.rotation = Quaternion.Euler(0, yRotation, 0);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0, 0);
        //orientation.rotation = Quaternion.Euler(0, yRotation, 0);


        //--------KEYBOARD-------//
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        Vector3 moveDirection = Vector3.zero;
        //forward.y = 0;
        //forward.Normalize();


        if (Input.GetKey(KeyCode.W))
            moveDirection += forward;
        if (Input.GetKey(KeyCode.S))
            moveDirection -= forward;
        if (Input.GetKey(KeyCode.A))
            moveDirection -= right;
        if (Input.GetKey(KeyCode.D))
            moveDirection += right;

        moveDirection.Normalize();
        transform.position += moveDirection * cameraSpeed * Time.deltaTime;



    }
}
