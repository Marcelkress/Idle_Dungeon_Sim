using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour, IHealth
{
    public int maxHealth = 3;
    public int currentHealth;
    public bool dead;
    public UnityEvent TakeDamageEvent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        TakeDamageEvent.Invoke();
        //Debug.Log("Current health: " + currentHealth);

        if (currentHealth <= 0)
        {
            dead = true;
            Invoke(nameof(DestroyAfterDelay), 0.5f);
        }
        else
        {
            dead = false;
        }
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    void DestroyAfterDelay()
    {
        Destroy(this.gameObject);
    }
}

public interface IHealth
{
    public void TakeDamage(int damage);
    public int GetHealth();
}
