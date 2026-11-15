
using System.Collections;
using UnityEngine;
using TMPro;

public class PistolRaycast : MonoBehaviour
{
    public static PistolRaycast Instance { get; private set; }

    [Header("Pistol Settings")]
    public float damage = 25f;
    [SerializeField] private float range = 100f;
    public float shotsPerSecond = 6f;

    [Header("Ammunition")]
    [SerializeField] private int magazineCapacity = 12;
    [SerializeField] private int startingReserveAmmo = SurvivalBalance.PistolStartingReserve;
    [SerializeField] private int maxReserveAmmo = SurvivalBalance.PistolReserveCap;
    [SerializeField] private float reloadDuration = 1.5f;
    [SerializeField] private TMP_Text ammoText;

    [Header("Weapon Animation")]
    [SerializeField] private Animator weaponAnimator;
    [SerializeField] private ParticleSystem muzzleFlash;

    [Header("Testing")]
    [SerializeField] private bool logMisses = false;

    private static readonly int FireHash =
        Animator.StringToHash("Fire");

    private static readonly int ReloadHash =
        Animator.StringToHash("Reload");

    private int currentAmmo;
    private int reserveAmmo;
    private int lastPreparedWave;

    private float nextFireTime;
    private bool isReloading;
    private bool emergencyAmmoUsed;

    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    public bool IsReloading => isReloading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Multiple PistolRaycast instances detected.");
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        magazineCapacity = Mathf.Max(1, magazineCapacity);
        maxReserveAmmo = SurvivalBalance.PistolReserveCap;
        startingReserveAmmo = SurvivalBalance.PistolStartingReserve;
        damage = SurvivalBalance.PistolDamage;

        currentAmmo = magazineCapacity;

        reserveAmmo = Mathf.Clamp(
            startingReserveAmmo, 0, maxReserveAmmo);

        UpdateAmmoUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        PrepareAmmoForNewWave();

        if (!Application.isMobilePlatform && Input.GetMouseButtonDown(0))
            Fire();

        if (Input.GetKeyDown(KeyCode.R))
            ReloadWeapon();
    }

    private void PrepareAmmoForNewWave()
    {
        if (WaveManager.Instance == null)
            return;

        int wave = WaveManager.Instance.currentWave;

        if (wave <= 0 || wave == lastPreparedWave)
            return;

        int[] waveCounts = WaveManager.Instance.zombiesPerWave;

        if (waveCounts == null || wave > waveCounts.Length)
            return;

        int target = SurvivalBalance.PistolWaveTarget(wave, waveCounts[wave - 1], waveCounts.Length, WaveManager.Instance.WavePlayerCount);
        int extraAmmo = Mathf.Max(0, target - currentAmmo - reserveAmmo);
        reserveAmmo = Mathf.Min(maxReserveAmmo, reserveAmmo + extraAmmo);

        emergencyAmmoUsed = false;
        lastPreparedWave = wave;

        UpdateAmmoUI();
    }

    public void Fire()
    {
        if (GameOverlay.BlockInput) return;
        PlayerHealth ownerHealth = GetComponentInParent<PlayerHealth>();
        var loadout = ownerHealth != null ? ownerHealth.GetComponent<PlayerLoadout>() : null;
        if (loadout != null && (loadout.SecondarySelected || loadout.ShopOpen)) return;
        if (!isActiveAndEnabled || (ownerHealth != null && !ownerHealth.CanAct)) return;
        if (isReloading)
            return;

        if (Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
        {
            if (reserveAmmo <= 0 && !emergencyAmmoUsed && (loadout == null || !loadout.HasSecondaryAmmo))
            {
                reserveAmmo = SurvivalBalance.EmergencyRounds;
                emergencyAmmoUsed = true;

                Debug.LogWarning("Emergency magazine granted.");
            }

            ReloadWeapon();
            return;
        }

        nextFireTime = Time.time +
            1f / Mathf.Max(0.1f, shotsPerSecond);

        currentAmmo--;
        UpdateAmmoUI();

        if (weaponAnimator != null &&
            weaponAnimator.isActiveAndEnabled)
        {
            weaponAnimator.ResetTrigger(ReloadHash);
            weaponAnimator.SetTrigger(FireHash);
        }

        if (muzzleFlash != null)
            muzzleFlash.Play(true);

        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            range,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            ZombieHealth zombie =
                hit.collider.GetComponentInParent<ZombieHealth>();

            if (zombie != null)
            {
                bool aliveBefore = !zombie.IsDead;
                zombie.TakeDamage(damage * (loadout != null ? loadout.DamageMultiplier : 1f));
                if (aliveBefore) PlayerHealthUI.Local?.ShowHit();
            }
            else if (logMisses)
            { Debug.Log("Pistol hit scenery."); }
        }
        else if (logMisses)
        {
            Debug.Log("Pistol missed.");
        }
    }

    public void ReloadWeapon()
    {
        if (GameOverlay.BlockInput) return;
        PlayerHealth ownerHealth = GetComponentInParent<PlayerHealth>();
        var loadout = ownerHealth != null ? ownerHealth.GetComponent<PlayerLoadout>() : null;
        if (loadout != null && (loadout.SecondarySelected || loadout.ShopOpen)) return;
        if (!isActiveAndEnabled || (ownerHealth != null && !ownerHealth.CanAct)) return;
        if (isReloading)
            return;

        if (currentAmmo >= magazineCapacity)
            return;

        if (reserveAmmo <= 0)
            return;

        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;

        if (weaponAnimator != null &&
            weaponAnimator.isActiveAndEnabled)
        {
            weaponAnimator.ResetTrigger(FireHash);
            weaponAnimator.SetTrigger(ReloadHash);
        }

        UpdateAmmoUI();

        yield return new WaitForSeconds(reloadDuration);

        int neededAmmo = magazineCapacity - currentAmmo;

        int ammoToLoad = Mathf.Min(
            neededAmmo, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        isReloading = false;

        UpdateAmmoUI();
    }

    public void AddAmmoReward(int amount)
    {
        if (amount <= 0)
            return;

        int previousAmmo = reserveAmmo;

        reserveAmmo = Mathf.Min(
            reserveAmmo + amount,
            maxReserveAmmo);

        int addedAmmo = reserveAmmo - previousAmmo;

        UpdateAmmoUI();
    }

    public void AddAmmoForWave(int amount)
    {
        if (amount <= 0)
            return;

        reserveAmmo = Mathf.Min(
            reserveAmmo + amount,
            maxReserveAmmo);

        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.gameObject.SetActive(false); // One shared ammunition display.
            ammoText.text = isReloading
                ? "RELOADING..."
                : currentAmmo + " / " + reserveAmmo;
        }
    }
}
