using UnityEngine;

public class Hazard : MonoBehaviour
{
    public bool instaKill = false;
    public int damageTaken = 1;
    
    private bool isTouchingHazard = false;
    private HealthComponent currentHealthComponent;

    /// <summary>
    /// Take damage if the player is touching the hazard
    /// </summary>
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
                if(instaKill)
                {
                    GameManager.Instance.PlayerDeath();
                    return;
                }
                
                isTouchingHazard = true;
                currentHealthComponent = healthComponent;
            }
        }
    }

    /// <summary>
    /// Handle the player exiting the hazard
    /// </summary>
    /// <param name="obj"></param>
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
