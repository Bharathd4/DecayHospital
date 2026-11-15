
using UnityEngine;
using Unity.Netcode;

public class CoOpZombieHealth : NetworkBehaviour
{
    [Header("Zombie Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int killReward = 100;

    [Header("Kill Rewards")]
    [SerializeField] private float healthReward = SurvivalBalance.KillHealing;
    [SerializeField] private int ammoReward = SurvivalBalance.KillAmmo;

    private NetworkVariable<float> currentHealth =
        new NetworkVariable<float>(
            100f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

    private NetworkVariable<bool> isDead =
        new NetworkVariable<bool>(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

    public float CurrentHealth => currentHealth.Value;
    private NetworkVariable<float> networkMaxHealth = new NetworkVariable<float>(100f);
    public float MaxHealth => IsSpawned ? networkMaxHealth.Value : maxHealth;
    public int KillReward => killReward;
    private readonly NetworkVariable<bool> useMelty = new NetworkVariable<bool>();
    public bool UseMelty => useMelty.Value;
    public int VisualVariant => variant.Value;
    readonly NetworkVariable<int> appearance = new NetworkVariable<int>(0);
    public int Appearance => appearance.Value;

    private readonly NetworkVariable<int> variant = new NetworkVariable<int>(0);
    public void ConfigureVariant(int kind, float hp, int reward)
    {
        if (!IsServer) return;
        ConfigureStats(hp,reward); variant.Value = kind;
    }
    void VariantChanged(int before, int after) { if (after != 0) GetComponent<ZombieAI>()?.ConfigureVariant(after); }
    public override void OnNetworkDespawn() { variant.OnValueChanged -= VariantChanged; if (isDead.Value) GetComponent<ZombieAppearance>()?.ShowDeath(); }
    public override void OnNetworkSpawn()
    {
        variant.OnValueChanged += VariantChanged;
        VariantChanged(0,variant.Value);
        if (IsServer)
        {
            useMelty.Value = true;
            appearance.Value = Random.Range(0,3);
            networkMaxHealth.Value = maxHealth;
            currentHealth.Value = maxHealth;
            isDead.Value = false;
        }
    }

    public void ConfigureStats(float health, int reward)
    {
        if (!IsServer)
            return;

        maxHealth = Mathf.Max(1f, health);
        networkMaxHealth.Value = maxHealth;
        killReward = Mathf.Max(0, reward);
        healthReward = SurvivalBalance.KillHealing;
        ammoReward = SurvivalBalance.KillAmmo;
        currentHealth.Value = maxHealth;
    }

    public void TakeDamage(float damage, ulong attackerClientId)
    {
        if (!IsServer || isDead.Value || damage <= 0f)
            return;
        ConfirmHitClientRpc(new ClientRpcParams { Send = new ClientRpcSendParams {
            TargetClientIds = new ulong[] { attackerClientId } } });

        currentHealth.Value = Mathf.Max(
            0f,
            currentHealth.Value - damage);

        if (currentHealth.Value <= 0f)
            Die(attackerClientId);
    }

    private void Die(ulong attackerClientId)
    {
        if (!IsServer || isDead.Value)
            return;

        isDead.Value = true;

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.RegisterCoOpZombieKilled(
                killReward);
        }

        float healthRestored = 0f;
        // Health is authoritative on the host; only ammunition is awarded locally.
        if (NetworkManager.ConnectedClients.TryGetValue(attackerClientId, out NetworkClient killer)
            && killer.PlayerObject != null)
        {
            killer.PlayerObject.GetComponent<PlayerLoadout>()?.AwardCredits(killReward);
            PlayerHealth killerHealth = killer.PlayerObject.GetComponent<PlayerHealth>();
            if (killerHealth != null)
            {
                float before = killerHealth.CurrentHealth;
                killerHealth.Heal(healthReward);
                healthRestored = killerHealth.CurrentHealth - before;
            }
        }

        // Reward only the player who delivered the killing shot.
        ClientRpcParams target = new ClientRpcParams
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new ulong[] { attackerClientId }
            }
        };

        GiveKillerRewardClientRpc(
            healthRestored,
            ammoReward,
            killReward,
            target);

        ShowDeathClientRpc();
        NetworkObject.Despawn(true);
    }

    [ClientRpc]
    private void ShowDeathClientRpc() => GetComponent<ZombieAppearance>()?.ShowDeath();

    [ClientRpc]
    private void ConfirmHitClientRpc(ClientRpcParams target = default)
    {
        PlayerHealthUI.Local?.ShowHit();
    }

    [ClientRpc]
    private void GiveKillerRewardClientRpc(
        float healthAmount,
        int ammoAmount,
        int scoreAmount,
        ClientRpcParams clientRpcParams = default)
    {
        // This RPC is sent only to the client who got the kill.
        CoOpPistolRaycast pistol =
            CoOpPistolRaycast.LocalInstance;

        int before = pistol != null ? pistol.ReserveAmmo : 0;
        if (pistol != null) pistol.AddAmmoReward(ammoAmount);
        PlayerHealthUI.Local?.ShowReward(scoreAmount, healthAmount,
            pistol != null ? pistol.ReserveAmmo - before : 0);
    }
}
