using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionScript : MonoBehaviour
{
    const float MAX_FORCE = 100;

    [Range(0, MAX_FORCE)]
    public float force = 5f;

    public float radius = 5f;
    public float upwardModifier = 1f;

    public bool oneShot = true;
    public bool used { get; private set; }

    private void OnDrawGizmos()
    {
        Gizmos.DrawIcon(transform.position + new Vector3(0,0.25f,0), "explosion.png");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.Lerp(Color.yellow, Color.red, force / MAX_FORCE);
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    public void Reset()
    {
        used = false;
    }

    public void Explode()
    {
        if (oneShot && used)
            return;

        used = true;
        Collider[] explodedObjects = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider collider in explodedObjects)
        {
            Rigidbody r = collider.GetComponent<Rigidbody>();
            if (r == null)
                continue;

            r.AddExplosionForce(force, transform.position, radius, upwardModifier, ForceMode.Impulse);
        }
    }
}
