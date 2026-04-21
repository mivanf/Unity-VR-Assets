using UnityEngine;

public class Bullet : MonoBehaviour
{
    private bool hasHit = false;
    private Collider bulletCollider;

    void Awake()
    {
        // Ambil collider peluru (Capsule Collider)
        bulletCollider = GetComponent<Collider>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // Cegah collision lebih dari 1 kali
        if (hasHit) return;

        // Peluru hanya bereaksi ke botol
        if (collision.gameObject.CompareTag("Bottle") ||
            collision.gameObject.CompareTag("ResetBottle"))
        {
            hasHit = true;

            if (bulletCollider != null)
                bulletCollider.enabled = false;

            // Hancurkan peluru
            Destroy(gameObject);
        }
    }
}
