
using UnityEngine;

public class damage : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player != null)
        {
            HealthBar health = FindAnyObjectByType<HealthBar>();

            if (health != null)
            {
                health.TakeDamage();
            }
        }
    }
}
