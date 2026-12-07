using UnityEngine;
using UnityEngine.UI;

public class SnowballThrower : MonoBehaviour
{
    [SerializeField] private InputReader input;
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private Snowball snowballPrefab;
    [SerializeField] private Rigidbody playerBody;

    [Header("Throw")]
    [SerializeField] private float minSpeed;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float maxChargeTime;
    [SerializeField] private float loftAngle;
    [SerializeField] private float cooldown;
    [SerializeField, Range(0f, 1f)] private float inheritVelocity;
    [SerializeField, Range(0f, 1f)] private float minCharge;
    [SerializeField] private Slider chargeSlider;
    [SerializeField] private GameObject sliderHolder;
    private float _chargeStart;
    private bool _charging;
    private float _nextThrowTime;

    private void OnEnable()
    {
        input.AttackPressed += OnAttackPressed;
        input.AttackReleased += OnAttackReleased;
    }

    private void OnDisable()
    {
        input.AttackPressed -= OnAttackPressed;
        input.AttackReleased -= OnAttackReleased;
    }

    public float ChargeNormalized =>
        _charging ? Mathf.Clamp01((Time.time - _chargeStart) / maxChargeTime) : 0f;

    private void OnAttackPressed()
    {
        if (Time.time < _nextThrowTime) return;
        _charging = true;
        _chargeStart = Time.time;
    }
    private void Update()
    {
        if(ChargeNormalized > 0)
        {
            sliderHolder.SetActive(true);
            chargeSlider.value = ChargeNormalized;
        }
        else
        {
            sliderHolder.SetActive (false);
        }
    }
    private void OnAttackReleased()
    {
        if (!_charging) return;

        var charge = ChargeNormalized;
        _charging = false;

        if (charge < minCharge) 
            return; //throw was too weak

        _nextThrowTime = Time.time + cooldown;
        var power = Mathf.Clamp01((charge * charge + charge * 2f) / 3f);
        var speed = Mathf.Lerp(minSpeed, maxSpeed, power);
        var direction = Quaternion.AngleAxis(-loftAngle, cameraHolder.right) * cameraHolder.forward;
        var velocity = direction * speed + playerBody.linearVelocity * inheritVelocity;

        Throw(throwPoint.position, velocity);
    }

    //make this rpc for multiplayer
    private void Throw(Vector3 origin, Vector3 velocity)
    {
        var ball = Instantiate(snowballPrefab);
        ball.Launch(origin, velocity, Time.time);
    }
}