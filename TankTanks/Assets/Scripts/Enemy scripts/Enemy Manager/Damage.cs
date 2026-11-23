using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AdaptivePerformance;

public class Damage : MonoBehaviour
{
    public PlayerHealth pHealth;
    public int damage; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerHealth>().currentHealth -= damage;
            Debug.Log("damage taken");
        }
    }
}

