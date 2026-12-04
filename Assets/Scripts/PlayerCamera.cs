using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private InputReader input;
    [SerializeField] private Transform cameraHolder;
    
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float maxLookAngle;

    private Rigidbody _rb;
    private float _yaw;
    private float _pitch;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _yaw = transform.eulerAngles.y;
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
        => UpdateLook();

    private void FixedUpdate()
        => _rb.MoveRotation(Quaternion.Euler(0f, _yaw, 0f));

    private void UpdateLook()
    {
        var look = input.Look * mouseSensitivity;

        _yaw += look.x;
        _pitch -= look.y;
        _pitch = Mathf.Clamp(_pitch, -maxLookAngle, maxLookAngle);

        cameraHolder.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }
    
    //camera vfx like shake, maybe snow png overlay when hit, toggle camera change here for ragdoll/emote
}