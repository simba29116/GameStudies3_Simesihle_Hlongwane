using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.VisualScripting;


public class HitScanFinal : MonoBehaviour
{ 
    [Header("References")]
    public Transform RayCastPoint;

    [Header("Pool Tags")]
    public string TrailPoolTag = "BulletTrail";
    public string ImpactPoolTag = "ImpactEffect";
    public string MuzzleFlashPoolTag = "MuzzleFlash";

    [Header("Settings")]
    public bool AddBulletSpread = true;
    public Vector3 BulletSpread = new Vector3(0.1f, 0.1f, 0.1f);
    public float ShootDelay = 0.2f;
    public float MissDistance = 200f;
    public LayerMask Mask;

    [Header("Damage")]
    public float Damage = 10f;

    [Header("Heat")]
    public float MaxHeat = 100f;
    public float CurrentHeat = 0f;

    public float HeatPerShot = 10f;
    public float CoolRate = 15f;
    public float OverheatThreshold = 100f;
    public float CooldownThreshold = 30f;
    private bool isOverheated;

    [Header("Bullet Trail")]
    public float BulletSpeed = 200f;

    [Header("UI")]
    public Image HeatBar;
    public Image OverheatWarning;

    [Header("Infinite Ammo UI")]
    public Image InfiniteAmmoBar;

    private float infiniteAmmoDuration;
    private float infiniteAmmoTimeRemaining;
    private bool infiniteAmmoActive; 

    [Header(("Powerup InfiniteAmmo"))]
    private Coroutine infiniteAmmoCoroutine;
    private float originalHeatPerShot;

    [Header("Accuracy")]
    public bool FirstShotAccuracy = true;

    public float BaseSpread = 0f;
    public float MaxSpread = 0.25f;
    public float SpreadIncreasePerShot = 0.02f;
    public float SpreadRecoveryRate = 0.15f;

    public float FirstShotResetTime = 0.5f;

    private float currentSpread;



    private float LastShootTime;
    private bool isShooting;
    public bool HasShot;

    private PlayerInput playerInput;
    private InputAction shootAction;


    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        shootAction = playerInput.actions["Shooting"];
        
    }

    private void Start()
    {

        currentSpread = BaseSpread;

        UpdateHeatUI();
        showimage();

        if (InfiniteAmmoBar != null)
        {
            InfiniteAmmoBar.fillAmount = 0f;
            InfiniteAmmoBar.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        shootAction.performed += Shooting;
        shootAction.canceled += OnShootCanceled;
    }

    private void OnDisable()
    {
        shootAction.performed -= Shooting;
        shootAction.canceled -= OnShootCanceled;
    }

    private void Shooting(InputAction.CallbackContext ctx)
    {
        HasShot = true;
        isShooting = true;
    }

    private void OnShootCanceled(InputAction.CallbackContext ctx)
    {
        isShooting = false;
    }

    private void Update()
    {

        if (CurrentHeat > 0)
        {
            CurrentHeat -= CoolRate * Time.deltaTime;
            CurrentHeat = Mathf.Clamp(CurrentHeat, 0, MaxHeat);

            UpdateHeatUI();

            if (isOverheated && CurrentHeat <= CooldownThreshold)
            {
                isOverheated = false;
            }


        }

        if (isShooting &&
        Time.time - LastShootTime >= ShootDelay &&!isOverheated)
        {
            Shoot();
        }


        currentSpread = Mathf.MoveTowards(currentSpread,BaseSpread,SpreadRecoveryRate * Time.deltaTime);


        if (infiniteAmmoActive)
        {
            infiniteAmmoTimeRemaining -= Time.deltaTime;

            if (InfiniteAmmoBar != null)
            {
                InfiniteAmmoBar.fillAmount =
                    infiniteAmmoTimeRemaining / infiniteAmmoDuration;
            }
        }
    }

    public void Shoot()
    {
        CurrentHeat += HeatPerShot;

        if (CurrentHeat >= OverheatThreshold)
        {
            CurrentHeat = MaxHeat;
            isOverheated = true;
        }
        
        UpdateHeatUI();

        LastShootTime = Time.time;

        currentSpread += SpreadIncreasePerShot;
        currentSpread = Mathf.Clamp(currentSpread,BaseSpread,MaxSpread );

        // Muzzle Flash
        SpawnMuzzleFlash();

        Vector3 direction = GetDirection();

        Debug.DrawRay(RayCastPoint.position, direction * MissDistance, Color.red, 1f);

        Vector3 endPoint;

        if (Physics.Raycast(
            RayCastPoint.position, direction, out RaycastHit hit, Mathf.Infinity, Mask))
        {
            endPoint = hit.point;

            SpawnImpact(hit);
            //Damage Enemy 
            EnemyHealth2 enemyHealth = hit.collider.GetComponentInParent<EnemyHealth2>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(Damage);
                Debug.Log($"Hit {hit.collider.name} for {Damage} damage.");
            }

        }
        else
        {
            endPoint = RayCastPoint.position + direction * MissDistance;
        }

        SpawnBulletTrail(endPoint);


        
    }

    private void SpawnBulletTrail(Vector3 endPoint)
    {
        GameObject trailObj = GenericPooling.Instance.SpawnFromPool(TrailPoolTag, RayCastPoint.position, Quaternion.identity);

        if (trailObj == null)
            return;

        TrailRenderer trail = trailObj.GetComponent<TrailRenderer>();

        trail.Clear();

        StartCoroutine(AnimateTrail(trail, endPoint));
    }

    private void SpawnImpact(RaycastHit hit)
    {
        GameObject impactObj = GenericPooling.Instance.SpawnFromPool(ImpactPoolTag, hit.point, Quaternion.LookRotation(hit.normal));

        if (impactObj == null)
            return;

        ParticleSystem impact =
            impactObj.GetComponent<ParticleSystem>();

        impact.Clear();
        impact.Play();

        StartCoroutine(
            DisableParticleAfterDuration(
                impact));
    }

    private Vector3 GetDirection()
    {
        Vector3 direction = RayCastPoint.forward;

        bool firstAccurateShot =
            FirstShotAccuracy &&
            Time.time - LastShootTime >= FirstShotResetTime;

        float spreadAmount = firstAccurateShot ? 0f : currentSpread;

        // Horizontal spread only
        direction += RayCastPoint.right *
            Random.Range(-spreadAmount, spreadAmount);

        return direction.normalized;
    }


    private IEnumerator AnimateTrail(
     TrailRenderer trail,
     Vector3 hitPoint)
    {
        Vector3 startPosition = trail.transform.position;

        float distance = Vector3.Distance(startPosition, hitPoint);
        float travelTime = distance / BulletSpeed;

        float elapsedTime = 0f;

        while (elapsedTime < travelTime)
        {
            float t = elapsedTime / travelTime;

            trail.transform.position = Vector3.Lerp(
                startPosition,
                hitPoint,t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        trail.transform.position = hitPoint;

        yield return new WaitForSeconds(trail.time);

        trail.Clear();
        trail.gameObject.SetActive(false);
    }

    private IEnumerator DisableParticleAfterDuration(ParticleSystem particle)
    {
        if (particle == null)
            yield break;

        while (particle != null && particle.IsAlive(true))
        {
            yield return null;
        }

        if (particle == null)
            yield break;

        particle.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        particle.gameObject.SetActive(false);
    }


    private void SpawnMuzzleFlash()
    {
        GameObject muzzleObj = GenericPooling.Instance.SpawnFromPool(
            MuzzleFlashPoolTag,
            RayCastPoint.position,
            RayCastPoint.rotation
        );

        if (muzzleObj == null)
            return;

        ParticleSystem muzzle = muzzleObj.GetComponent<ParticleSystem>();

        if (muzzle == null)
        {
            Debug.LogWarning(
                $"Muzzle flash object '{muzzleObj.name}' has no ParticleSystem."
            );
            return;
        }

        muzzle.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        muzzle.Play();

        StartCoroutine(DisableParticleAfterDuration(muzzle));
    }

    private void UpdateHeatUI()
    {
        if (HeatBar != null)
        {
            HeatBar.fillAmount = CurrentHeat / MaxHeat;
        }

        float heatPercent = CurrentHeat / MaxHeat;
        if (OverheatWarning != null)
        {
            Color warningColor = OverheatWarning.color;

            // Starts becoming visible at 60% heat
           float warningAlpha =
                Mathf.InverseLerp(0.6f, 1f, heatPercent);

            warningColor.a = warningAlpha * 0.4f;

            OverheatWarning.color = warningColor;
        }
    }

    public void showimage()
    {
        Debug.Log("show image");
        OverheatWarning.gameObject.SetActive(true);
    }


    public void ActivateInfiniteAmmo(float duration)
    {
        if (infiniteAmmoCoroutine != null)
        {
            StopCoroutine(infiniteAmmoCoroutine);
        }

        infiniteAmmoCoroutine = StartCoroutine(InfiniteAmmoRoutine(duration));
    }

    private IEnumerator InfiniteAmmoRoutine(float duration)
    {
        originalHeatPerShot = HeatPerShot;

        HeatPerShot = 0f;

        infiniteAmmoDuration = duration;
        infiniteAmmoTimeRemaining = duration;
        infiniteAmmoActive = true;

        if (InfiniteAmmoBar != null)
        {
            InfiniteAmmoBar.gameObject.SetActive(true);
            InfiniteAmmoBar.fillAmount = 1f;
        }

        Debug.Log("Infinite Ammo Started");

        yield return new WaitForSeconds(duration);

        HeatPerShot = originalHeatPerShot;

        infiniteAmmoActive = false;

        if (InfiniteAmmoBar != null)
        {
            InfiniteAmmoBar.fillAmount = 0f;
            InfiniteAmmoBar.gameObject.SetActive(false);
        }

        Debug.Log("Infinite Ammo Ended");

        infiniteAmmoCoroutine = null;
    }
}

