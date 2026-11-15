
using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    [Header("Zombie Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int killReward = 100;

    [Header("Kill Rewards")]
    [SerializeField] private float healthReward = SurvivalBalance.KillHealing;
    [SerializeField] private int ammoReward = SurvivalBalance.KillAmmo;

    private float currentHealth;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public int KillReward => killReward;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
    }

    public void ConfigureStats(float health, int reward)
    {
        maxHealth = Mathf.Max(1f, health);
        killReward = Mathf.Max(0, reward);
        healthReward = SurvivalBalance.KillHealing;
        ammoReward = SurvivalBalance.KillAmmo;
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(
            0f, currentHealth - damage);

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.RegisterZombieKilled(killReward);
        }

        int ammoBefore = PistolRaycast.Instance != null ? PistolRaycast.Instance.ReserveAmmo : 0;
        if (PistolRaycast.Instance != null)
        {
            PistolRaycast.Instance.AddAmmoReward(ammoReward);
        }

        PlayerHealth playerHealth =
            PlayerHealth.FindLocalPlayer();

        if (playerHealth != null) playerHealth.GetComponent<PlayerLoadout>()?.AwardCredits(killReward);
        float healthBefore = playerHealth != null ? playerHealth.CurrentHealth : 0;
        if (playerHealth != null)
        {
            playerHealth.Heal(healthReward);
        }

        PlayerHealthUI.Local?.ShowReward(killReward,
            playerHealth != null ? playerHealth.CurrentHealth - healthBefore : 0,
            PistolRaycast.Instance != null ? PistolRaycast.Instance.ReserveAmmo - ammoBefore : 0);

        GetComponent<ZombieAppearance>()?.ShowDeath();
        Destroy(gameObject);
    }
}
