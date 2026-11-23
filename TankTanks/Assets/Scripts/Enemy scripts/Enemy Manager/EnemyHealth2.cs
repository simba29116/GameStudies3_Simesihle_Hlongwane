using UnityEngine;

public class EnemyHealth2 : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 50f;
    private float currentHealth;

    [Header("Loot Drops")]
    [SerializeField] private string commonDropTag;
    [SerializeField] private string rareDropTag;

    [Range(0, 100)]
    [SerializeField] private float noDropChance = 50f;

    [Range(0, 100)]
    [SerializeField] private float commonDropChance = 40f;

    [Range(0, 100)]
    [SerializeField] private float rareDropChance = 10f;

    private void OnEnable()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        Debug.Log($"{gameObject.name} took {damage} damage");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Enemy died");
        DropLoot();

        gameObject.SetActive(false);
    }

    private void DropLoot()
    {
        Debug.Log("Dropping loot...");
        float roll = Random.Range(0f, 100f);

        if (roll < noDropChance)
        {
            print("No loot dropped.");
            return; // Nothing drops
            
        }

        if (roll < noDropChance + commonDropChance)
        {
            GenericPooling.Instance.SpawnFromPool(
                commonDropTag,
                transform.position,
                Quaternion.identity);
            print("Common loot dropped.");
        }
        else
        {
            GenericPooling.Instance.SpawnFromPool(
                rareDropTag,
                transform.position,
                Quaternion.identity);
            print("Rare loot dropped.");
        }
    }
}

