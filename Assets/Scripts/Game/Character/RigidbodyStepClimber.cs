using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RigidbodyStepClimber : MonoBehaviour
{
    [Header("Ayarlar")]
    [Tooltip("Ne kadar yüksekliğe kadar tırmanabilir? (Örn: 0.4 basamak boyu)")]
    [SerializeField] private float maxStepHeight = 0.4f;

    [Tooltip("Tırmanma ne kadar yumuşak olsun? (Yüksek değer = Hızlı tırmanma)")]
    [SerializeField] private float stepSmooth = 10f;

    [Tooltip("Hangi objeler basamak sayılır? (Player layer hariç her şey olmalı)")]
    [SerializeField] private LayerMask groundLayer = 1;

    private Rigidbody _rb;
    private CapsuleCollider _collider;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<CapsuleCollider>();
    }

    private void FixedUpdate()
    {
        HandleStepClimbing();
    }

    private void HandleStepClimbing()
    {
        if (_rb.linearVelocity.sqrMagnitude < 0.1f) return;

        Vector3 moveDir = new Vector3(_rb.linearVelocity.x, 0, _rb.linearVelocity.z).normalized;

        if (moveDir == Vector3.zero) return;

        Vector3 bottomPos = transform.position + Vector3.up * 0.05f;

        bool hitLower = Physics.Raycast(bottomPos, moveDir, out RaycastHit hitInfoLower, _collider.radius + 0.2f, groundLayer);

        if (hitLower)
        {
            Vector3 upperRayOrigin = bottomPos + Vector3.up * maxStepHeight;

            bool hitUpper = Physics.Raycast(upperRayOrigin, moveDir, out RaycastHit hitInfoUpper, _collider.radius + 0.3f, groundLayer);

            if (!hitUpper)
            {

                _rb.position += new Vector3(0, stepSmooth * Time.deltaTime, 0);

                 _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0, _rb.linearVelocity.z);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (_collider == null) _collider = GetComponent<CapsuleCollider>();

        Vector3 bottomPos = transform.position + Vector3.up * 0.05f;
        Vector3 moveDir = transform.forward;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(bottomPos, bottomPos + moveDir * (_collider.radius + 0.2f));

        Gizmos.color = Color.green;
        Vector3 upperRayOrigin = bottomPos + Vector3.up * maxStepHeight;
        Gizmos.DrawLine(upperRayOrigin, upperRayOrigin + moveDir * (_collider.radius + 0.3f));
    }
}