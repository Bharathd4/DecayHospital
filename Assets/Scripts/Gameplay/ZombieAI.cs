
using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieAI : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    public float detectionRange = 20f;
    [SerializeField] private float targetRefreshInterval = 1f;

    [Header("Movement")]
    public float movementSpeed = 2.2f;
    public float attackRange = 1.6f;

    [Header("Crowd Handling")]
    [SerializeField] private float stuckCheckInterval = 1f;
    [SerializeField] private float stuckRecoveryTime = 2.5f;
    [SerializeField] private float movementThreshold = 0.2f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;

    private NavMeshAgent agent;
    private NetworkObject networkObject;

    private float nextAttackTime;
    private float nextPathUpdate;
    private float nextTargetRefresh;
    private float nextStuckCheck;
    private float stuckTimer;

    private Vector3 lastPosition;
    private int configuredVariant;
    private Vector3 originalVisualScale;
    bool guarding, alerted;
    float guardUntil, previousHealth = -1;
    Vector3 approachOffset;
    NavMeshPath approachPath;

    private void Awake()
    {
        if (GetComponent<ZombieAppearance>() == null) gameObject.AddComponent<ZombieAppearance>();
        approachPath = new NavMeshPath();
        agent = GetComponent<NavMeshAgent>();
        networkObject = GetComponent<NetworkObject>();
        var visualAnimator = GetComponentInChildren<Animator>();
        movementSpeed = 1.4f; // Normal walkers; special variants override this after spawning.
        if (visualAnimator != null) visualAnimator.speed = .8f;
        originalVisualScale = visualAnimator != null ? visualAnimator.transform.localScale : Vector3.one;
    }

    private void Start()
    {
        ApplyMovementSettings();
        float angle = Random.Range(0f, Mathf.PI * 2f);
        approachOffset = new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle)) * Random.Range(2f,4f);
        var hp = GetComponent<ZombieHealth>(); var netHp = GetComponent<CoOpZombieHealth>();
        float max = netHp != null ? netHp.MaxHealth : hp != null ? hp.MaxHealth : 100;
        guarding = max < SurvivalBalance.BossHealth && Random.value < .65f &&
            Physics.Raycast(transform.position + Vector3.up * .8f, Vector3.up, 20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        guardUntil = Time.time + 120f;

        lastPosition = transform.position;
        RefreshTarget();
    }

    private void ApplyMovementSettings()
    {
        if (agent == null)
            return;

        agent.speed = movementSpeed;
        agent.angularSpeed = 540f;
        agent.acceleration = 12f;
        agent.autoBraking = true;
        agent.autoRepath = true;

        agent.obstacleAvoidanceType =
            ObstacleAvoidanceType.HighQualityObstacleAvoidance;

        // Give zombies different avoidance priorities.
        agent.avoidancePriority = Random.Range(30, 70);
    }

    private bool IsMultiplayer()
    {
        return NetworkManager.Singleton != null &&
               NetworkManager.Singleton.IsListening;
    }

    private void RefreshTarget()
    {
        if (IsMultiplayer())
        {
            // Only the server selects targets.
            if (!NetworkManager.Singleton.IsServer)
                return;

            PlayerHealth[] players =
                FindObjectsByType<PlayerHealth>();

            Transform closestPlayer = null;
            float closestDistance = float.MaxValue;

            foreach (PlayerHealth health in players)
            {
                if (health == null ||
                    !health.gameObject.activeInHierarchy || health.IsDead)
                    continue;

                NetworkObject playerNetworkObject =
                    health.GetComponent<NetworkObject>();

                if (playerNetworkObject == null ||
                    !playerNetworkObject.IsSpawned)
                    continue;

                float distance = Vector3.Distance(
                    transform.position,
                    health.transform.position
                );

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPlayer = health.transform;
                }
            }

            player = closestPlayer;
        }
        else
        {
            // SOLO player detection.
            GameObject playerObject =
                GameObject.Find("FPS_Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        nextTargetRefresh =
            Time.time + targetRefreshInterval;
    }

    public int VisualVariant => configuredVariant;

    public void ConfigureVariant(int kind)
    {
        if (configuredVariant == kind) return;
        configuredVariant = kind;
        movementSpeed = kind == 1 ? 3.6f : 1.3f;
        attackDamage = kind == 1 ? 8f : 20f;
        attackCooldown = kind == 1 ? 1f : 1.8f;
        gameObject.name = kind == 1 ? "Runner" : "Brute";
        // Preserve the imported scale and make the silhouettes distinct.
        var animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.transform.localScale = originalVisualScale * (kind == 1 ? .9f : 1.2f);
            animator.speed = kind == 1 ? 1.5f : .75f;
        }
        var block = new MaterialPropertyBlock();
        Color tint = kind == 1 ? new Color(.9f,.58f,.3f) : new Color(.48f,.65f,.55f);
        foreach (var renderer in GetComponentsInChildren<Renderer>())
        {
            renderer.GetPropertyBlock(block); block.SetColor("_BaseColor",tint); block.SetColor("_Color",tint); renderer.SetPropertyBlock(block);
        }
        ApplyMovementSettings();
    }

    public void ConfigureBoss()
    {
        movementSpeed = 1.4f;
        attackDamage = 25f;
        attackCooldown = 1.2f;

        ApplyMovementSettings();
    }

    private void Update()
    {
        // Clients receive zombie movement through NetworkTransform.
        if (networkObject != null &&
            networkObject.IsSpawned &&
            IsMultiplayer() &&
            !NetworkManager.Singleton.IsServer)
        {
            if (agent.enabled)
                agent.enabled = false;

            return;
        }

        if (agent == null ||
            !agent.enabled ||
            !agent.isOnNavMesh)
            return;

        if (WaveManager.Instance != null && WaveManager.Instance.RunEnded)
        {
            agent.isStopped = true;
            return;
        }

        if (player != null)
        {
            PlayerHealth targetHealth = player.GetComponent<PlayerHealth>();
            if (targetHealth != null && targetHealth.IsDead)
            {
                player = null;
                RefreshTarget();
            }
        }

        // Periodically find the nearest player.
        if (Time.time >= nextTargetRefresh)
            RefreshTarget();

        if (player == null ||
            !player.gameObject.activeInHierarchy)
        {
            agent.isStopped = true;
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        var soloHealth = GetComponent<ZombieHealth>(); var coopHealth = GetComponent<CoOpZombieHealth>();
        float hp = coopHealth != null ? coopHealth.CurrentHealth : soloHealth != null ? soloHealth.CurrentHealth : 100;
        if (previousHealth >= 0 && hp < previousHealth) alerted = true;
        previousHealth = hp;
        if (guarding && !alerted)
        {
            Vector3 eye = transform.position + Vector3.up * .5f;
            Vector3 target = player.position + Vector3.up;
            bool seesPlayer = distance < 8f && (!Physics.Linecast(eye,target,out var sight,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) || sight.transform.IsChildOf(player));
            alerted = seesPlayer || Time.time >= guardUntil;
            if (!alerted) { agent.isStopped = true; if(agent.hasPath)agent.ResetPath(); return; }
        }

        // Wave enemies must keep approaching from the expanded spawn area.
        if (distance > detectionRange && (WaveManager.Instance == null || !WaveManager.Instance.RunActive))
        {
            agent.isStopped = true;
            if (agent.hasPath) agent.ResetPath();
            return;
        }

        if (distance <= attackRange)
        {
            agent.isStopped = true;

            FacePlayer();
            AttackPlayer();
        }
        else
        {
            agent.isStopped = false;

            if (Time.time >= nextPathUpdate && !agent.pathPending)
            {
                nextPathUpdate = Time.time + Random.Range(.35f,.65f);
                Vector3 destination = player.position;
                if (distance > 6f && NavMesh.SamplePosition(player.position + approachOffset,out var spread,2f,NavMesh.AllAreas) &&
                    agent.CalculatePath(spread.position,approachPath) && approachPath.status == NavMeshPathStatus.PathComplete)
                    destination = spread.position;
                agent.SetDestination(destination);
            }

            CheckIfStuck();
        }
    }

    private void CheckIfStuck()
    {
        if (Time.time < nextStuckCheck)
            return;

        nextStuckCheck =
            Time.time + stuckCheckInterval;

        float movedDistance = Vector3.Distance(
            transform.position,
            lastPosition
        );

        lastPosition = transform.position;

        if (agent.hasPath &&
            !agent.pathPending &&
            agent.remainingDistance > attackRange &&
            movedDistance < movementThreshold)
        {
            stuckTimer += stuckCheckInterval;

            if (stuckTimer >= stuckRecoveryTime)
            {
                // Recalculate the path toward the current target.
                if (agent.hasPath) agent.ResetPath();
                nextPathUpdate = Time.time + .25f;
                agent.SetDestination(player.position);

                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
    }

    private void FacePlayer()
    {
        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                8f * Time.deltaTime
            );
        }
    }

    private void AttackPlayer()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime =
            Time.time + attackCooldown;

        PlayerHealth health =
            player.GetComponent<PlayerHealth>();

        if (health != null && !health.IsDead)
            health.TakeDamage(attackDamage);
    }
}
