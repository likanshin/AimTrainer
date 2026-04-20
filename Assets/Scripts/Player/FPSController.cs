using UnityEngine;

public class FPSController : MonoBehaviour
{
    [Header("Camera")]
    public Camera playerCamera;
    public Transform cameraHolder;

    [Header("Mouse Settings")]
    public float mouseSensitivity = 0.8f;
    public float minVerticalAngle = -80f;
    public float maxVerticalAngle = 80f;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;

    private float verticalRotation = 0f;
    private CharacterController characterController;
    private bool isLocked = true;
    private const float VALORANT_SENSITIVITY_FACTOR = 0.122f;

    public float MouseSensitivity
    {
        get => mouseSensitivity;
        set => mouseSensitivity = Mathf.Clamp(value, 0.1f, 5f);
    }

    public bool IsLocked
    {
        get => isLocked;
        set
        {
            isLocked = value;
            Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isLocked;
        }
    }

    void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (cameraHolder == null)
        {
            cameraHolder = transform.Find("CameraHolder");
        }

        if (playerCamera == null && cameraHolder != null)
        {
            playerCamera = cameraHolder.GetComponentInChildren<Camera>();
        }
    }

    void Start()
    {
        IsLocked = false;
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing)
        {
            if (IsLocked) IsLocked = false;
            return;
        }

        if (!IsLocked) IsLocked = true;

        HandleMouseLook();
        HandleMovement();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity * VALORANT_SENSITIVITY_FACTOR;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity * VALORANT_SENSITIVITY_FACTOR;

        transform.Rotate(0f, mouseX, 0f);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, minVerticalAngle, maxVerticalAngle);

        if (cameraHolder != null)
        {
            cameraHolder.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }

    void HandleMovement()
    {
        if (characterController == null) return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;

        characterController.SimpleMove(moveDirection * speed);
    }

    public void ResetRotation()
    {
        verticalRotation = 0f;
        if (cameraHolder != null)
        {
            cameraHolder.localRotation = Quaternion.identity;
        }
        transform.rotation = Quaternion.identity;
    }
}
