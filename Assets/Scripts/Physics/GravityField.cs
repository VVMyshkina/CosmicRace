using UnityEngine;

public class GravityField : MonoBehaviour
{
    [SerializeField] private float gravityConstant = 80f;
    [SerializeField] private float gravitationalRadius = 8f;
    [SerializeField] private float minDistance = 0.5f;

    private int _playerLayerMask;

    void Awake()
    {
        _playerLayerMask = LayerMask.GetMask("Player");
    }

    void FixedUpdate()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, gravitationalRadius, _playerLayerMask);

        foreach (var hit in hits)
        {
            Rigidbody2D rb = hit.attachedRigidbody;
            if (rb == null) continue;

            Vector2 direction = (Vector2)transform.position - rb.position;
            float distance = direction.magnitude;

            if (distance < minDistance) continue;

            float forceMagnitude = gravityConstant / (distance * distance);
            rb.AddForce(direction.normalized * forceMagnitude, ForceMode2D.Force);
        }
    }

    public bool IsInRange(Vector2 position)
    {
        return Vector2.Distance(transform.position, position) <= gravitationalRadius;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 0f, 0.25f);
        Gizmos.DrawSphere(transform.position, gravitationalRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, minDistance);
    }
}
