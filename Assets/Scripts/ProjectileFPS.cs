using UnityEngine;
public class ProjectileFPS : MonoBehaviour

{
    Rigidbody rb;
    private bool hasImpacted;
    float projectileVelocity = 10f;
    float projectileLifeTime = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * projectileVelocity;
        Destroy(gameObject, projectileLifeTime);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasImpacted) return;

        hasImpacted = true;

        Collider col = collision.collider;

        if (col.TryGetComponent(out TargetFPS currentTarget))
        {
            currentTarget.RegisterHit();
        }
        Destroy(gameObject);
    }
}