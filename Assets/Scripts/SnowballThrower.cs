using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SnowballThrower : MonoBehaviour
{
    [Header("straight up bullshit")]
    [SerializeField] private InputReader input;
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private Snowball snowballPref;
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
    
    [Header("Trajectory")]
    [SerializeField] private LineRenderer lr;
    [SerializeField] private Transform landingMarker;
    [SerializeField] private float previewStep;
    [SerializeField] private float maxPreviewTime;
    [SerializeField] private LayerMask hitMask;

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

    private void Update()
    {
        if (_charging)
            UpdateTrajectory();
        else
            HideTrajectory();
        
        if(ChargeNormalized > 0)
        {
            sliderHolder.SetActive(true);
            chargeSlider.value = ChargeNormalized;
        }
        else
            sliderHolder.SetActive (false);
    }

    private void UpdateTrajectory()
    {
        var charge = ChargeNormalized;
        var power = Mathf.Clamp01((charge * charge + charge * 2f) / 3f);
        var speed = Mathf.Lerp(minSpeed, maxSpeed, power);

        var direction = Quaternion.AngleAxis(-loftAngle, cameraHolder.right) * cameraHolder.forward;
        var velocity = direction * speed + playerBody.linearVelocity * inheritVelocity;

        var origin = throwPoint.position;

        lr.positionCount = 0;
        lr.enabled = true;
        landingMarker.gameObject.SetActive(false);

        var points = new List<Vector3>();

        var lastPos = origin;

        for (var t = previewStep; t <= maxPreviewTime; t += previewStep)
        {
            var newPos = origin + velocity * t + .5f * t * t * Physics.gravity;
            var delta = newPos - lastPos;
            var dst = delta.magnitude;

            if (dst > .0001f && Physics.SphereCast(lastPos, snowballPref.Radius, delta / dst, out var hit, dst, hitMask,
                    QueryTriggerInteraction.Ignore))
            {
                points.Add(hit.point);

                lr.positionCount = points.Count;
                lr.SetPositions(points.ToArray());

                landingMarker.position = hit.point;
                landingMarker.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                landingMarker.gameObject.SetActive(true);

                return;
            }

            points.Add(newPos);
            lastPos = newPos;
        }

        lr.positionCount = points.Count;
        lr.SetPositions(points.ToArray());
    }

    private void HideTrajectory()
    {
        lr.enabled = false;
        landingMarker.gameObject.SetActive(false);
    }
    
    private void OnAttackPressed()
    {
        if (Time.time < _nextThrowTime) return;
        _charging = true;
        _chargeStart = Time.time;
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
        var ball = Instantiate(snowballPref);
        ball.Launch(origin, velocity, Time.time);
    }
}