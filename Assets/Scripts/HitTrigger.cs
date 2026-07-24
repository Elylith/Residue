using UnityEngine;

public class HitTrigger : MonoBehaviour
{
    public float damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(damage);
            collision.GetComponentInChildren<DamageFlash>().CallDamageFlash();
        }
    }
}
