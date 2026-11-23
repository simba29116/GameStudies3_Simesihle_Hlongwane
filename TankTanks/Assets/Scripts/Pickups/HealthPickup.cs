using UnityEngine;


public class HealthPickup : PickUpBase
{
    [SerializeField] private int healthAmount = 25;

    protected override void ApplyEffect(GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health == null)
            return;

        health.currentHealth += healthAmount;

        if (health.currentHealth > health.maxHealth)
        {
            health.currentHealth = health.maxHealth;
        }
    }
}
