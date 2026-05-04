using UnityEngine;

public class BoundaryKill : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D col)
    {
        Debug.Log($"[BOUNDARY] {name} hit '{col.collider.name}' tag='{col.collider.tag}'");
        if (!col.collider.CompareTag("Player")) return;

        ShipController ship = col.collider.GetComponent<ShipController>();
        if (ship != null) ship.Die();

        if (GameManager.Instance != null)
            GameManager.Instance.OnPlayerDeath();
    }
}
