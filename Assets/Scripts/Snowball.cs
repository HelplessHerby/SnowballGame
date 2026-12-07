using UnityEngine;

public class Snowball : MonoBehaviour
{
    [SerializeField] private float radius;
    [SerializeField] private float lifetime;
    [SerializeField] private LayerMask hitMask;
    
    public float Radius => radius;

    private Vector3 _origin;
    private Vector3 _velocity;
    private float _startTime;
    private Vector3 _lastPos;
    private bool _active;

    public void Launch(Vector3 origin, Vector3 velocity, float startTime)
    {
        _origin = origin;
        _velocity = velocity;
        _startTime = startTime;
        _lastPos = _origin;
        transform.position = origin;
        _active = true;
    }

    private void Update()
    {
        if (!_active) 
            return;
        
        var t = Time.time - _startTime;
        if (t > lifetime)
        {
            Destroy(gameObject);
            return;
        }

        var newPos = _origin + _velocity * t + .5f * t * t * Physics.gravity;
        var delta = newPos - _lastPos;
        var dst = delta.magnitude;

        if (dst > .0001f && Physics.SphereCast(_lastPos, radius, delta / dst, out var hit, dst, hitMask,
                QueryTriggerInteraction.Ignore))
        {
            OnHit(hit);
            return;
        }
        
        transform.position = newPos;
        _lastPos = newPos;
    }

    private void OnHit(RaycastHit hit)
    {
        _active = false;
        transform.position = hit.point;
        
        //TODO:
        //if hits a player then do shit (server decides ts)
        
        Destroy(gameObject);
    }
}
