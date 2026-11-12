using UnityEngine;

public class InfiniteAmmoBase : PickUpBase
{
    [SerializeField] private float duration = 10f;

    public UniversalPowerupBar PowerupBar;

    protected override void ApplyEffect(GameObject player)
    {
        HitScanFinal gun = player.GetComponentInChildren<HitScanFinal>();

        if (gun == null)
        {
            Debug.LogWarning("Could not find HitScanFinal on player.");
            return;
        }

        if (PowerupBar != null)
        {
            PowerupBar.StartTimer(duration, Color.yellow);
        }

        gun.ActivateInfiniteAmmo(duration);

        Debug.Log($"Infinite Ammo Activated for {duration} seconds");
    }
}
