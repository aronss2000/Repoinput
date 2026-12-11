using UnityEngine;

public class ProjectileFPS : MonoBehaviour
{
    [SerializeField] private float projectileVelocity = 25f;
    [SerializeField] private float projectileLifeTime = 4f;

    private Rigidbody rb;
    private bool hasImpacted;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * projectileVelocity;
        Destroy(gameObject, projectileLifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasImpacted) return;

        hasImpacted = true;

        TargetFPS currentTarget = collision.collider.GetComponentInParent<TargetFPS>();
        if (currentTarget != null)
        {
            currentTarget.RegisterHit();
        }

        Destroy(gameObject);
    }
}