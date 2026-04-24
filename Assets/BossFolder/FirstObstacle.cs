using UnityEngine;

public class FirstObstacle : MonoBehaviour, IDamageable
{

    public int maxHealth = 3;
    public int currentHealth;

    [SerializeField] GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth; // Set current health to maximum at start
    }

    public void TakeDamage(int damage) // Called when this enemy receives damage
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{maxHealth}");

        // Destroy the enemy when health reaches zero
        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
