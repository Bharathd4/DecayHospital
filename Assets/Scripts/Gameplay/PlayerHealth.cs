using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    public float maxHealth = 100f;
    private readonly NetworkVariable<float> networkHealth = new NetworkVariable<float>(100f);
    private float soloHealth;
    private bool wasDead;

    public float CurrentHealth => IsSpawned ? networkHealth.Value : soloHealth;
    public bool IsDead => CurrentHealth <= 0f;
    public bool IsLocalPlayerHealth => !IsSpawned || IsOwner;
    public bool CanAct => !IsDead && !(WaveManager.Instance != null && WaveManager.Instance.RunEnded);

    private void Awake() { soloHealth = maxHealth; }

    public override void OnNetworkSpawn()
    {
        networkHealth.OnValueChanged += OnHealthChanged;
        if (IsServer) networkHealth.Value = maxHealth;
        wasDead = IsDead;
        ApplyControls();
    }

    public override void OnNetworkDespawn()
    {
        networkHealth.OnValueChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(float previous, float current) { ApplyControls(); }

    public void TakeDamage(float damage)
    {
        if (!CanAct || damage <= 0f || (IsSpawned && !IsServer)) return;
        SetHealth(CurrentHealth - damage);
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f || (IsSpawned && !IsServer)) return;
        SetHealth(CurrentHealth + amount);
    }

    public void RestoreFullHealth()
    {
        if (IsDead || (IsSpawned && !IsServer)) return;
        SetHealth(maxHealth);
    }

    // Called by the host only after a teammate has cleared a non-final wave.
    public void ReviveForNextWave()
    {
        if (!IsSpawned || !IsServer) return;
        SetHealth(maxHealth);
    }

    private void SetHealth(float value)
    {
        value = Mathf.Clamp(value, 0f, maxHealth);
        if (IsSpawned) networkHealth.Value = value;
        else soloHealth = value;
        ApplyControls();
    }

    public void ApplyControls()
    {
        bool active = IsLocalPlayerHealth && CanAct;
        FPSMovement movement = GetComponent<FPSMovement>();
        if (movement != null) movement.enabled = active;
        PistolRaycast solo = GetComponentInChildren<PistolRaycast>(true);
        if (solo != null) solo.enabled = active && !IsSpawned;
        CoOpPistolRaycast coop = GetComponentInChildren<CoOpPistolRaycast>(true);
        if (coop != null) coop.enabled = active && IsSpawned;

        if (IsLocalPlayerHealth)
        {
            if (!CanAct)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else if (wasDead)
            {
                Cursor.lockState = Application.isMobilePlatform ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
        wasDead = IsDead;
    }

    public static PlayerHealth FindLocalPlayer()
    {
        bool networked = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        foreach (PlayerHealth health in FindObjectsByType<PlayerHealth>())
        {
            if (networked ? health.IsSpawned && health.IsOwner : !health.IsSpawned)
                return health;
        }
        return null;
    }
}
