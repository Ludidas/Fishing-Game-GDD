using UnityEngine;
using UnityEngine.Rendering;

public class HealthComponent : MonoBehaviour
{
    [SerializeField]
    private int currHealth;
    [SerializeField]
    private int maxHealth;
    [SerializeField]
    private int maxInvincibilityTimer;

    private float invincibilityTimer;
    private bool recentlyTookDamage = false;

    /// <summary>
    /// Update invincibility timer when applicable
    /// </summary>
    void Update()
    {
        if(recentlyTookDamage)
        {
            if(invincibilityTimer > 0f)
            {
                invincibilityTimer -= Time.deltaTime;
            }
        }
        else
        {
            if(invincibilityTimer <= 0f)
            {
                invincibilityTimer = 0f;
                recentlyTookDamage = false;
            }
        }
    }

    /// <summary>
    /// Takes damage from the specified amount.
    /// </summary>
    /// <param name="damage">The amount of damage to take.</param>
    public void TakeDamage(int damage)
    {
        if(invincibilityTimer <= 0f)
        {
            recentlyTookDamage = true;
            invincibilityTimer = maxInvincibilityTimer;
            currHealth -= damage;
            currHealth = Mathf.Clamp(currHealth, 0, maxHealth);
            if (currHealth <= 0)
            {
                Die();
            }
        }
    }

    /// <summary>
    /// Heals by the specified amount.
    /// </summary>
    /// <param name="amount">The amount to heal by.</param>
    public void Heal(int amount)
    {
        currHealth += amount;
        currHealth = Mathf.Clamp(currHealth, 0, maxHealth);
    }

    /// <summary>
    /// Sets the current health to the maximum health.
    /// </summary>
    public void SetMaxHealth()
    {
        currHealth = maxHealth;
    }

    /// <summary>
    /// Calls the object's death function
    /// </summary>
    private void Die()
    {
        GameManager.Instance.PlayerDeath();
    }
}
