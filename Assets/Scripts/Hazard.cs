using UnityEngine;

public class Hazard : MonoBehaviour
{
    public int damageTaken = 1;
    
    private bool isTouchingHazard = false;
    private HealthComponent currentHealthComponent;

    void Update()
    {
        if(isTouchingHazard) currentHealthComponent?.TakeDamage(damageTaken);
    }

    /// <summary>
    /// Handle the player entering the hazard
    /// </summary>
    /// <param name="obj">The collider that triggered the hazard</param>
    void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.CompareTag("Player"))
        {
            if (obj.TryGetComponent(out HealthComponent healthComponent))
            {
                isTouchingHazard = true;
                currentHealthComponent = healthComponent;
            }
        }
    }

    void OnTriggerExit2D(Collider2D obj)
    {
        if (obj.CompareTag("Player"))
        {
            if (obj.TryGetComponent(out HealthComponent healthComponent))
            {
                isTouchingHazard = false;
                currentHealthComponent = null;
            }
        }
    }
}
