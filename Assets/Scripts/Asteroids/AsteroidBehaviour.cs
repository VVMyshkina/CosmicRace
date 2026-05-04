using UnityEngine;

public class AsteroidBehaviour : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 20f;

    [Header("VFX")]
    [SerializeField] private GameObject explosionVFXPrefab;

    void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.collider.CompareTag("Player")) return;

        var ship = col.collider.GetComponentInParent<ShipController>();
        if (ship == null) return;
        if (ship.IsInvincible) return;

        SpawnExplosion(col.contacts[0].point);
        ship.Die();

        if (GameManager.Instance != null)
            GameManager.Instance.OnPlayerDeath();
    }

    void SpawnExplosion(Vector2 position)
    {
        if (explosionVFXPrefab != null)
        {
            var go = Instantiate(explosionVFXPrefab, position, Quaternion.identity);
            Destroy(go, 3f);
        }
    }
}
