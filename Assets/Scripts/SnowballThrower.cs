
using UnityEngine;

public class SnowballThrower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputReader input;
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private Snowball snowballPrefab;
    [SerializeField] private Rigidbody playerBody;
    [SerializeField] private GameObject ballInHand;

    [Header("Throw Settings")]
    [SerializeField] private float throwSpeed = 20f;
    [SerializeField] private float cooldown = 0.5f;
    [SerializeField] private float inheritVelocity = 0.5f;

    private float cooldownTimer;

    private void OnEnable()
    {
        input.AttackPressed += ThrowSnowball;
    }

    private void OnDisable()
    {
        input.AttackPressed -= ThrowSnowball;
    }

    private void Start()
    {
        ballInHand.SetActive(true);
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer <= 0f)
            {
                ballInHand.SetActive(true);
            }
        }
    }

    private void ThrowSnowball()
    {
        if (cooldownTimer > 0f)
            return;

        Snowball snowball = Instantiate(
            snowballPrefab,
            throwPoint.position,
            Quaternion.identity
        );

        Vector3 direction = cameraHolder.forward;

        snowball.Throw(
            direction,
            throwSpeed,
            playerBody.linearVelocity * inheritVelocity
        );

        ballInHand.SetActive(false);
        cooldownTimer = cooldown;
    }
}
