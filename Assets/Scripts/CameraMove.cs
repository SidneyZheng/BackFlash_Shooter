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
#if UNITY_EDITOR
    [SerializeField] private bool useValorant;
    [SerializeField] private float valorantSensitivity;
    [SerializeField] private long receivedRawMouseX;
    [SerializeField] private long appliedRawMouseX;
#else
    private bool useValorant;
    private float valorantSensitivity;
#endif
    private bool started;
    private float rawInputMissingSince = -1f;
    private float bufferedLegacyMouseX;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb = GetComponent<Rigidbody>();
        sensMouse = PlayerPrefs.GetFloat("MouseSensitivity", sensMouse);
#if UNITY_EDITOR
        receivedRawMouseX = 0;
        appliedRawMouseX = 0;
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
        if (useValorant)
            WindowsRawMouse.Stop();
        useValorant = false;
    }

    private void StartMouseInput()
    {
        rawInputMissingSince = -1f;
        bufferedLegacyMouseX = 0f;
        if (PlayerPrefs.GetInt(ValorantSensitivity.ProfileKey) != ValorantSensitivity.ProfileIndex)
            return;

        useValorant = WindowsRawMouse.TryStart();
        if (!useValorant)
            Debug.LogWarning("VALORANT raw mouse input is unavailable. Using BackFlash Shooter sensitivity.", this);
    }

    private float ReadHorizontalRotation()
    {
        float legacyMouseX = Input.GetAxisRaw("Mouse X") * (1f / 60f) * sensMouse;
        if (!useValorant)
            return legacyMouseX;

        int counts = WindowsRawMouse.TakeHorizontalCounts();
#if UNITY_EDITOR
        receivedRawMouseX += counts;
#endif
        if (!Application.isFocused || Cursor.lockState != CursorLockMode.Locked)
        {
            rawInputMissingSince = -1f;
            bufferedLegacyMouseX = 0f;
            return 0f;
        }

        if (counts != 0)
        {
            rawInputMissingSince = -1f;
            bufferedLegacyMouseX = 0f;
#if UNITY_EDITOR
            appliedRawMouseX += counts;
#endif
            return ValorantSensitivity.HorizontalDegrees(counts, valorantSensitivity);
        }

        if (rawInputMissingSince < 0f)
        {
            if (legacyMouseX == 0f)
                return 0f;

            rawInputMissingSince = Time.unscaledTime;
        }

        bufferedLegacyMouseX += legacyMouseX;
        if (Time.unscaledTime - rawInputMissingSince < 0.25f)
            return 0f;

        WindowsRawMouse.Stop();
        useValorant = false;
        Debug.LogWarning("VALORANT horizontal input did not receive mouse counts. Using BackFlash Shooter sensitivity for this session.", this);
        return bufferedLegacyMouseX;
    }

    // Update is called once per frame
    void Update()
    {

        //-------MOUSE-------//
        float mouseX = ReadHorizontalRotation();
        float mouseY = Input.GetAxisRaw("Mouse Y") * (1f / 60f) * sensMouse;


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
