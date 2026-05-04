using UnityEngine;

// Attached to Main Camera. Handles follow, zoom and screen shake without Cinemachine complexity.
public class CameraController : MonoBehaviour
{
    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private float minOrthoSize = 7f;
    [SerializeField] private float maxOrthoSize = 14f;
    [SerializeField] private float zoomLerpSpeed = 2f;

    private Camera _cam;
    private ShipController _ship;
    private float _shakeTimer;
    private float _shakeMagnitude;

    void Awake()
    {
        _cam = GetComponent<Camera>();
        // Force z=-10 so sprites at z=0 are within the view frustum
        transform.position = new Vector3(transform.position.x, transform.position.y, -10f);
    }

    void Start()
    {
        _ship = FindAnyObjectByType<ShipController>();
        if (_ship != null)
        {
            // Snap camera to ship immediately on start
            transform.position = new Vector3(_ship.transform.position.x, _ship.transform.position.y, -10f);
        }
    }

    void LateUpdate()
    {
        if (_ship == null || !_ship.gameObject.activeSelf) return;

        // Smooth follow
        Vector3 target = new Vector3(_ship.transform.position.x, _ship.transform.position.y, -10f);
        transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * followSpeed);

        // Dynamic zoom based on speed
        float speed = _ship.Rb.linearVelocity.magnitude;
        float t = Mathf.Clamp01(speed / _ship.MaxSpeed);
        float targetSize = Mathf.Lerp(minOrthoSize, maxOrthoSize, t);
        _cam.orthographicSize = Mathf.Lerp(_cam.orthographicSize, targetSize, Time.deltaTime * zoomLerpSpeed);

        // Screen shake decay
        if (_shakeTimer > 0f)
        {
            _shakeTimer -= Time.deltaTime;
            Vector2 offset = Random.insideUnitCircle * _shakeMagnitude * (_shakeTimer / 0.3f);
            transform.position += (Vector3)offset;
        }
    }

    public void TriggerShake(float magnitude = 0.3f, float duration = 0.3f)
    {
        _shakeMagnitude = magnitude;
        _shakeTimer = duration;
    }
}
