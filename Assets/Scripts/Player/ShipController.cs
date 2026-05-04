using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(FuelSystem))]
public class ShipController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float thrustForce = 5f;
    [SerializeField] private float maxSpeed = 9f;
    [SerializeField] private float rotationSpeed = 200f;

    [Header("Death")]
    [SerializeField] private GameObject explosionPrefab;

    private Rigidbody2D _rb;
    private FuelSystem _fuelSystem;
    private ThrusterSystem _thrusterSystem;
    private bool _isThrusting;
    private float _invincibleTimer = 1f; // grace period at level start

    public Rigidbody2D Rb => _rb;
    public bool IsThrusting => _isThrusting;
    public float MaxSpeed => maxSpeed;
    public bool IsInvincible => _invincibleTimer > 0f;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _fuelSystem = GetComponent<FuelSystem>();
        _thrusterSystem = GetComponent<ThrusterSystem>();
    }

    void Update()
    {
        if (_invincibleTimer > 0f) _invincibleTimer -= Time.deltaTime;
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;

        RotateTowardsMouse();
        HandleThrust();
    }

    void RotateTowardsMouse()
    {
        if (Camera.main == null) return;

        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, 0f));
        Vector2 dir = ((Vector2)mouseWorld - (Vector2)transform.position).normalized;
        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        float newAngle = Mathf.MoveTowardsAngle(_rb.rotation, targetAngle, rotationSpeed * Time.deltaTime);
        _rb.MoveRotation(newAngle);
    }

    void HandleThrust()
    {
        var kb = Keyboard.current;

        bool wKey = kb.wKey.isPressed || kb.upArrowKey.isPressed;
        bool sKey = kb.sKey.isPressed || kb.downArrowKey.isPressed;
        bool aKey = kb.aKey.isPressed || kb.leftArrowKey.isPressed;
        bool dKey = kb.dKey.isPressed || kb.rightArrowKey.isPressed;

        bool anyInput = wKey || sKey || aKey || dKey;

        if (!anyInput || _fuelSystem.IsEmpty)
        {
            _isThrusting = false;
            _thrusterSystem?.SetThrusting(false);
            return;
        }

        // WASD/стрелки = мировые оси (W=вверх, S=вниз, A=влево, D=вправо)
        Vector2 thrustDir = Vector2.zero;
        if (wKey) thrustDir += Vector2.up;
        if (sKey) thrustDir += Vector2.down;
        if (aKey) thrustDir += Vector2.left;
        if (dKey) thrustDir += Vector2.right;

        if (thrustDir == Vector2.zero) return;
        thrustDir.Normalize();

        if (_fuelSystem.TryConsumeFuel(_fuelSystem.GetFuelCostPerThrust() * Time.deltaTime))
        {
            _rb.AddForce(thrustDir * thrustForce, ForceMode2D.Force);
            _rb.linearVelocity = Vector2.ClampMagnitude(_rb.linearVelocity, maxSpeed);
            _isThrusting = true;
            _thrusterSystem?.SetThrusting(true);
        }
        else
        {
            _isThrusting = false;
            _thrusterSystem?.SetThrusting(false);
        }
    }

    public void Die()
    {
        if (explosionPrefab != null)
        {
            var ex = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            ex.transform.localScale = Vector3.one * 2f;
            Destroy(ex, 2f);
        }

        var cam = FindAnyObjectByType<CameraController>();
        cam?.TriggerShake(0.5f, 0.4f);

        _rb.linearVelocity = Vector2.zero;
        gameObject.SetActive(false);
    }
}
