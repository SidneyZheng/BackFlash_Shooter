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
    private float backFlashHorizontalSensitivity;
#if UNITY_EDITOR
    [SerializeField] private bool useValorant;
    [SerializeField] private bool usingRawMouse;
    [SerializeField] private float valorantSensitivity;
    [SerializeField] private long receivedRawMouseX;
    [SerializeField] private long appliedRawMouseX;
    [SerializeField] private long receivedRawMouseY;
    [SerializeField] private long appliedRawMouseY;
#else
    private bool useValorant;
    private bool usingRawMouse;
    private float valorantSensitivity;
#endif
    private bool started;
    private bool discardNextMouseSample;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb = GetComponent<Rigidbody>();
        sensMouse = PlayerPrefs.GetFloat(BackFlashHorizontalSensitivity.LegacyKey, sensMouse);
        backFlashHorizontalSensitivity = BackFlashHorizontalSensitivity.Read(sensMouse);
#if UNITY_EDITOR
        receivedRawMouseX = 0;
        appliedRawMouseX = 0;
        receivedRawMouseY = 0;
        appliedRawMouseY = 0;
#endif
        valorantSensitivity = Mathf.Clamp(
            PlayerPrefs.GetFloat(ValorantSensitivity.ValueKey, ValorantSensitivity.Default),
            ValorantSensitivity.Minimum, ValorantSensitivity.Maximum);
        started = true;
        StartMouseInput();
    }

    private void OnEnable()
    {
        if (started)
            StartMouseInput();
    }

    private void OnDisable()
    {
        if (usingRawMouse)
            WindowsRawMouse.Stop();
        usingRawMouse = false;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            discardNextMouseSample = true;
    }

    private void StartMouseInput()
    {
        useValorant = PlayerPrefs.GetInt(ValorantSensitivity.ProfileKey) == ValorantSensitivity.ProfileIndex;
        usingRawMouse = WindowsRawMouse.TryStart();
        if (!usingRawMouse && WindowsRawMouse.IsSupported)
            Debug.LogWarning("Raw mouse input is unavailable. Using the BackFlash Shooter mouse axes.", this);
    }

    protected virtual bool MouseLookFocused => Application.isFocused;
    protected virtual bool MouseLookCursorLocked => Cursor.lockState == CursorLockMode.Locked;
    protected virtual float ReadLegacyHorizontalAxis() => Input.GetAxisRaw("Mouse X");
    protected virtual float ReadLegacyVerticalAxis() => Input.GetAxisRaw("Mouse Y");

    private Vector2 ReadMouseRotation()
    {
        bool canLook = MouseLookFocused && MouseLookCursorLocked;
        if (!canLook)
            discardNextMouseSample = true;

        int horizontal = 0;
        int vertical = 0;
        if (usingRawMouse)
        {
            if (!WindowsRawMouse.TryTakeCounts(out horizontal, out vertical))
            {
                WindowsRawMouse.Stop();
                usingRawMouse = false;
                Debug.LogWarning("Raw mouse receiver stopped. Using the BackFlash Shooter mouse axes.", this);
                return Vector2.zero;
            }
#if UNITY_EDITOR
            receivedRawMouseX += horizontal;
            receivedRawMouseY += vertical;
#endif
        }

        if (!canLook)
            return Vector2.zero;

        // Input may have accumulated while Unity was not updating.
        if (discardNextMouseSample)
        {
            discardNextMouseSample = false;
            return Vector2.zero;
        }

        if (!usingRawMouse)
            return new Vector2(
                BackFlashHorizontalSensitivity.FromLegacyAxis(ReadLegacyHorizontalAxis(), backFlashHorizontalSensitivity),
                BackFlashHorizontalSensitivity.FromLegacyAxis(ReadLegacyVerticalAxis(), sensMouse));

#if UNITY_EDITOR
        appliedRawMouseX += horizontal;
        appliedRawMouseY += vertical;
#endif
        float yaw = useValorant
            ? ValorantSensitivity.HorizontalDegrees(horizontal, valorantSensitivity)
            : BackFlashHorizontalSensitivity.FromRawCounts(horizontal, backFlashHorizontalSensitivity);
        // The two legacy axes have the same gain. Windows positive Y points down.
        float mouseY = -BackFlashHorizontalSensitivity.FromRawCounts(vertical, sensMouse);
        return new Vector2(yaw, mouseY);
    }

    // Update is called once per frame
    void Update()
    {

        //-------MOUSE-------//
        Vector2 mouse = ReadMouseRotation();


        yRotation += mouse.x;
        xRotation -= mouse.y;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);


        //rotate camera
        //transform.rotation = Quaternion.Euler(0, yRotation, 0);   Rigid Body Rotation Merged into Fixed

        playerCamera.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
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
