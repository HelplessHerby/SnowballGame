using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private InputReader input;
    [SerializeField] private Transform cameraHolder;

    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float maxLookAngle = 85f;

    private Rigidbody _rb;
    private float _yaw;
    private float _pitch;

    public float Yaw => _yaw;
    public Quaternion YawRotation => Quaternion.Euler(0f, _yaw, 0f);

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

    private void LateUpdate()
    {
        var look = input.Look * mouseSensitivity;

        _yaw += look.x;
        _pitch = Mathf.Clamp(_pitch - look.y, -maxLookAngle, maxLookAngle);

        cameraHolder.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }

    private void FixedUpdate()
    {
        _rb.angularVelocity = Vector3.zero;
        _rb.MoveRotation(YawRotation);
    }

    //camera vfx like shake, maybe snow png overlay when hit, toggle camera change here for ragdoll/emote
}