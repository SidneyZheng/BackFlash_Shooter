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

    private Rigidbody rb;
    private Vector3 moveDirection;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb = GetComponent<Rigidbody>();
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
        //transform.rotation = Quaternion.Euler(0, yRotation, 0);   Rigid Body Rotation Merged into Fixed

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0, 0);
        //orientation.rotation = Quaternion.Euler(0, yRotation, 0);


        //--------KEYBOARD-------//
        Quaternion rotation = Quaternion.Euler(0, yRotation, 0);

        Vector3 forward = rotation * Vector3.forward;
        Vector3 right = rotation * Vector3.right;
        moveDirection = Vector3.zero;
        //forward.y = 0;
        //forward.Normalize();


        if (IsMoveKeyHeld(KeyCode.W))
            moveDirection += forward;
        if (IsMoveKeyHeld(KeyCode.S))
            moveDirection -= forward;
        if (IsMoveKeyHeld(KeyCode.A))
            moveDirection -= right;
        if (IsMoveKeyHeld(KeyCode.D))
            moveDirection += right;

        moveDirection.Normalize();
        //transform.position += moveDirection * cameraSpeed * Time.deltaTime; |intended to replace the position rather than move it, so delete it.



    }

    protected virtual bool IsMoveKeyHeld(KeyCode key)
    {
        return Input.GetKey(key);
    }

    void FixedUpdate()
    {
        Vector3 targetVelocity = moveDirection * cameraSpeed;
        targetVelocity.y = rb.velocity.y;
        rb.velocity = targetVelocity;

        rb.MoveRotation(Quaternion.Euler(0, yRotation, 0));
    }
}
