using UnityEngine;

public abstract class PickUpBase : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private float lifetime = 30f;

    protected virtual void Start()
    {
        Invoke(nameof(DisablePickup), lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        ApplyEffect(other.gameObject);

        DisablePickup();
    }

    private void DisablePickup()
    {
        gameObject.SetActive(false);
    }

    protected abstract void ApplyEffect(GameObject player);
}
