using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameDiagnostics : MonoBehaviour
{
    private bool _shipWasAlive;

    void Start()
    {
        Debug.Log("=== ORBIT DRIFT DIAGNOSTICS ===");

        var ship = FindAnyObjectByType<ShipController>();
        if (ship == null)
            Debug.LogError("[DIAG] ShipController NOT FOUND!");
        else
        {
            _shipWasAlive = ship.gameObject.activeSelf;
            Debug.Log($"[DIAG] Ship pos={ship.transform.position} scale={ship.transform.localScale}");
            // Sprite is on the "Visual" child
            var sr = ship.GetComponentInChildren<SpriteRenderer>();
            Debug.Log($"[DIAG] Ship sprite={(sr?.sprite != null ? sr.sprite.name : "NULL")}");
        }

        var fuel = FindAnyObjectByType<FuelSystem>();
        if (fuel == null)
            Debug.LogError("[DIAG] FuelSystem NOT FOUND!");
        else
            Debug.Log($"[DIAG] Fuel: {fuel.CurrentFuel}/{fuel.MaxFuel}  costPerSec={fuel.GetFuelCostPerThrust()}");

        var cam = Camera.main;
        if (cam == null)
            Debug.LogError("[DIAG] Camera.main NOT FOUND — tag 'MainCamera' missing!");
        else
            Debug.Log($"[DIAG] Camera pos={cam.transform.position} orthoSize={cam.orthographicSize}");

        var light2D = FindAnyObjectByType<Light2D>();
        if (light2D == null)
            Debug.LogError("[DIAG] Global Light 2D NOT FOUND — sprites are BLACK!");
        else
            Debug.Log($"[DIAG] Light2D type={light2D.lightType} intensity={light2D.intensity}");

        var asteroids = FindObjectsByType<AsteroidBehaviour>(FindObjectsInactive.Exclude);
        Debug.Log($"[DIAG] Asteroids: {asteroids.Length}");

        var station = FindAnyObjectByType<OrbitalStation>();
        Debug.Log($"[DIAG] Station: {(station != null ? station.transform.position.ToString() : "NOT FOUND")}");

        Debug.Log("=== END DIAGNOSTICS ===");
    }

    void Update()
    {
        if (!_shipWasAlive) return;
        var ship = FindAnyObjectByType<ShipController>(FindObjectsInactive.Include);
        if (ship != null && !ship.gameObject.activeSelf)
        {
            Debug.LogError("[DIAG] Ship became DISABLED — OnPlayerDeath should have fired");
            _shipWasAlive = false;
        }
    }
}
