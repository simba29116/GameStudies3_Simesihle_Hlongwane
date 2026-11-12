using UnityEngine;
using System.Collections;

public class EnemyGun : MonoBehaviour
{
    [Header("References")]
    public EnemyAI enemyAI;
    public Transform firePoint;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float fireRate = 2f;
    public float bulletSpeed = 20f;

    private Coroutine shootRoutine;

    private void Start()
    {
        shootRoutine = StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        WaitForSeconds wait =
            new WaitForSeconds(1f / fireRate);

        while (true)
        {
            if (enemyAI.canShootPlayer)
            {
                Shoot();
            }

            yield return wait;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null)
            return;

        Transform player = enemyAI.player;

        if (player == null)
            return;

        Vector3 direction =
            (player.position - firePoint.position).normalized;

        GameObject bullet =
            Instantiate(
                bulletPrefab,
                firePoint.position,
                Quaternion.LookRotation(direction));

        if (bullet.TryGetComponent<Rigidbody>(
            out Rigidbody rb))
        {
            rb.linearVelocity =
                direction * bulletSpeed;
        }
    }
}

