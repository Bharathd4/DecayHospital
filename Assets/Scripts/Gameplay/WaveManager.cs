
using Unity.Netcode;
using System.Collections;
using UnityEngine;
using TMPro;

public class WaveManager : NetworkBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Zombie Prefabs")]
    public GameObject zombiePrefab;
    public GameObject coOpZombiePrefab;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;
    public Transform[] indoorSpawnPoints;

    [Header("Wave Settings")]
    public int[] zombiesPerWave = { 8, 12, 18, 23, 28 };
    public float spawnInterval = 1.5f;
    public float timeBetweenWaves = 25f;

    [Header("Progress")]
    public int currentWave = 0;
    public int zombiesAlive = 0;
    public int totalKills = 0;
    public int points = 0;
    public int completedWaves = 0;

    [Header("Victory Screen")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text wavesCompletedText;
    [SerializeField] private TMP_Text zombiesEliminatedText;
    [SerializeField] private TMP_Text finalScoreText;

    [Header("Main Menu Navigation")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject modeSelectionPanel;
    [SerializeField] private GameObject multiplayerPanel;


    private readonly NetworkVariable<double> supplyUntil = new NetworkVariable<double>(0);
    private double soloSupplyUntil;
    public float SupplySeconds => Mathf.Max(0f, (float)((IsSpawned ? supplyUntil.Value - NetworkManager.ServerTime.Time : soloSupplyUntil - Time.timeAsDouble)));
    public bool SupplyAvailable => !RunEnded && RunActive && SupplySeconds > 0;
    private IEnumerator SupplyBreak()
    {
        foreach (var loadout in FindObjectsByType<PlayerLoadout>())
            if (IsSpawned ? loadout.IsSpawned : !loadout.IsSpawned) loadout.AwardCredits(currentWave == 1 ? SurvivalBalance.WeaponCost : SurvivalBalance.BreakCredits);
        float duration = Mathf.Max(5f,timeBetweenWaves);
        if (IsSpawned) supplyUntil.Value = NetworkManager.ServerTime.Time + duration;
        else soloSupplyUntil = Time.timeAsDouble + duration;
        yield return new WaitForSeconds(duration);
        if (IsSpawned) supplyUntil.Value = 0; else soloSupplyUntil = 0;
    }

    private readonly NetworkVariable<int> wavePlayerCount = new NetworkVariable<int>(1);
    public int WavePlayerCount => IsSpawned ? wavePlayerCount.Value : 1;

    private int zombiesToSpawn;
    private bool gameWon;
    private bool soloDefeated;
    private readonly NetworkVariable<bool> netDefeated = new NetworkVariable<bool>(false);
    public bool RunWon => victoryShown;
    public bool RunActive => soloStarted || (IsSpawned && netWave.Value > 0);
    public bool ReturningToMenu => returningToMenu;
    public bool RunDefeated => IsSpawned ? netDefeated.Value : soloDefeated;
    public bool RunEnded => gameWon || victoryShown || RunDefeated || returningToMenu;

    private void CheckForDefeat()
    {
        if (RunEnded || (!soloStarted && !coOpStarted)) return;
        if (IsSpawned && !IsServer) return;
        bool alive = false;
        foreach (PlayerHealth health in FindObjectsByType<PlayerHealth>())
        {
            if (coOpStarted && (!health.IsSpawned ||
                !NetworkManager.Singleton.ConnectedClients.ContainsKey(health.OwnerClientId))) continue;
            if (!coOpStarted && health.IsSpawned) continue;
            if (!health.IsDead) { alive = true; break; }
        }
        if (alive) return;
        if (IsSpawned) netDefeated.Value = true;
        else soloDefeated = true;
        StopAllCoroutines();
    }
    private bool soloStarted;
    private bool coOpStarted;
    private bool victoryShown;


    // CO-OP network variables
    private NetworkVariable<int> netWave =
        new NetworkVariable<int>(0);

    private NetworkVariable<int> netAlive =
        new NetworkVariable<int>(0);

    private NetworkVariable<int> netKills =
        new NetworkVariable<int>(0);

    private NetworkVariable<int> netPoints =
        new NetworkVariable<int>(0);

    private NetworkVariable<int> netCompletedWaves =
        new NetworkVariable<int>(0);

    // ---------------- INITIALIZATION ----------------

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError(
                "WaveManager: Assign at least one Spawn Point."
            );

            enabled = false;
            return;
        }

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        Debug.Log(
            "WaveManager ready. Waiting for game mode selection."
        );
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        CheckForDefeat();
    }

    // ---------------- NETWORK INITIALIZATION ----------------

    public override void OnNetworkSpawn()
    {
        netWave.OnValueChanged += OnWaveChanged;
        netAlive.OnValueChanged += OnAliveChanged;
        netKills.OnValueChanged += OnKillsChanged;
        netPoints.OnValueChanged += OnPointsChanged;
        netCompletedWaves.OnValueChanged += OnCompletedWavesChanged;

        RefreshNetworkValues();
    }

    public override void OnNetworkDespawn()
    {
        netWave.OnValueChanged -= OnWaveChanged;
        netAlive.OnValueChanged -= OnAliveChanged;
        netKills.OnValueChanged -= OnKillsChanged;
        netPoints.OnValueChanged -= OnPointsChanged;
        netCompletedWaves.OnValueChanged -= OnCompletedWavesChanged;
        if (!returningToMenu && Application.isPlaying) ReturnToMainMenu();
    }

    // ---------------- SOLO MODE ----------------

    public void StartSoloWaves()
    {
        if (soloStarted)
            return;

        if (zombiePrefab == null)
        {
            Debug.LogError(
                "WaveManager: Assign the SOLO Zombie_Test prefab."
            );

            return;
        }

        soloStarted = true;

        currentWave = 0;
        zombiesAlive = 0;
        totalKills = 0;
        points = 0;
        completedWaves = 0;

        gameWon = false;
        victoryShown = false;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        StartCoroutine(SoloWaveRoutine());

        Debug.Log("SOLO survival started.");
    }

    private IEnumerator SoloWaveRoutine()
    {
        for (int i = 0; i < zombiesPerWave.Length; i++)
        {
            if (i > 0)
                yield return SupplyBreak();

            currentWave = i + 1;
            zombiesToSpawn = zombiesPerWave[i];

            Debug.Log(
                "SOLO Wave " + currentWave + " started."
            );


            while (zombiesToSpawn > 0)
            {
                if (SpawnSoloZombie()) zombiesToSpawn--;

                yield return new WaitForSeconds(spawnInterval);
            }


            // Wait until every zombie in this wave is killed.
            while (zombiesAlive > 0)
                yield return null;

            // Count completed wave.
            completedWaves++;

            // Restore player health after completing the wave.
            PlayerHealth playerHealth =
                PlayerHealth.FindLocalPlayer();

            if (playerHealth != null)
                playerHealth.RestoreFullHealth();
        }

        gameWon = true;

        Debug.Log("SOLO SURVIVAL COMPLETE!");

        ShowVictoryScreen(
            completedWaves,
            totalKills,
            points
        );
    }

    private bool SpawnSoloZombie()
    {
        Transform point = GetRandomSpawnPoint();

        if (point == null)
            return false;

        bool isBoss =
            currentWave == zombiesPerWave.Length &&
            zombiesToSpawn == 1;

        GameObject zombie = Instantiate(
            zombiePrefab,
            point.position,
            point.rotation
        );

        zombie.name = isBoss ? "Hospital_Boss" : "Zombie";

        ZombieAI ai = zombie.GetComponent<ZombieAI>();
        ZombieHealth health = zombie.GetComponent<ZombieHealth>();

        GameObject player = GameObject.Find("FPS_Player");

        if (ai != null && player != null)
            ai.player = player.transform;

        if (isBoss)
        {
            if (health != null)
                health.ConfigureStats(SurvivalBalance.Health(3, WavePlayerCount), SurvivalBalance.Reward(3));

            if (ai != null)
                ai.ConfigureBoss();

            Debug.Log("SOLO BOSS SPAWNED!");
        }

        if (!isBoss) ConfigureVariant(zombie, false);
        zombiesAlive++;
        return true;
    }

    public void RegisterZombieKilled(int reward = 100)
    {
        // Do not use the SOLO counter in a network session.
        if (NetworkManager.Singleton != null &&
            NetworkManager.Singleton.IsListening)
        {
            return;
        }

        zombiesAlive = Mathf.Max(0, zombiesAlive - 1);
        totalKills++;
        points += Mathf.Max(0, reward);

        Debug.Log(
            $"SOLO Kills: {totalKills} | Points: {points} | Zombies alive: {zombiesAlive}"
        );
    }

    // ---------------- CO-OP MODE ----------------

    public void StartCoOpWaves()
    {
        if (!IsSpawned || !IsServer)
        {
            Debug.LogError(
                "WaveManager must be spawned on the server before starting CO-OP."
            );

            return;
        }

        if (coOpStarted)
            return;

        if (coOpZombiePrefab == null)
        {
            Debug.LogError(
                "WaveManager: Assign the CO-OP CoOp_Zombie prefab."
            );

            return;
        }

        coOpStarted = true;
        gameWon = false;
        victoryShown = false;

        netWave.Value = 0;
        netAlive.Value = 0;
        netKills.Value = 0;
        netPoints.Value = 0;
        netCompletedWaves.Value = 0;

        completedWaves = 0;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        StartCoroutine(CoOpWaveRoutine());

        Debug.Log("CO-OP survival started by host.");
    }

    private IEnumerator CoOpWaveRoutine()
    {
        for (int i = 0; i < zombiesPerWave.Length; i++)
        {
            if (i > 0)
                yield return SupplyBreak();

            wavePlayerCount.Value = Mathf.Clamp(NetworkManager.Singleton.ConnectedClients.Count, 1, SurvivalBalance.MaxPlayers);
            netWave.Value = i + 1;
            currentWave = i + 1;

            zombiesToSpawn = zombiesPerWave[i];

            Debug.Log(
                "CO-OP Wave " + currentWave + " started."
            );


            while (zombiesToSpawn > 0)
            {
                if (SpawnCoOpZombie()) zombiesToSpawn--;

                yield return new WaitForSeconds(spawnInterval);
            }


            // Wait until all players have eliminated this wave.
            while (netAlive.Value > 0)
                yield return null;

            CheckForDefeat();
            if (RunDefeated) yield break;

            // Count completed CO-OP wave.
            netCompletedWaves.Value++;
            completedWaves = netCompletedWaves.Value;

            // The host heals survivors and revives fallen teammates between waves.
            foreach (PlayerHealth health in FindObjectsByType<PlayerHealth>())
            {
                if (!health.IsSpawned) continue;
                if (health.IsDead && i < zombiesPerWave.Length - 1)
                    health.ReviveForNextWave();
                else
                    health.RestoreFullHealth();
            }
        }

        gameWon = true;

        Debug.Log("ALL CO-OP WAVES COMPLETED!");

        ShowCoOpVictoryClientRpc(
            netCompletedWaves.Value,
            netKills.Value,
            netPoints.Value
        );
    }

    [ClientRpc]
    private void ShowCoOpVictoryClientRpc(
        int waves,
        int kills,
        int score)
    {
        gameWon = true;

        completedWaves = waves;
        totalKills = kills;
        points = score;

        ShowVictoryScreen(waves, kills, score);
    }

    private bool SpawnCoOpZombie()
    {
        if (!IsServer)
            return false;

        Transform point = GetRandomSpawnPoint();

        if (point == null)
            return false;

        bool isBoss =
            currentWave == zombiesPerWave.Length &&
            zombiesToSpawn == 1;

        GameObject zombie = Instantiate(
            coOpZombiePrefab,
            point.position,
            point.rotation
        );

        NetworkObject networkObject =
            zombie.GetComponent<NetworkObject>();

        if (networkObject == null)
        {
            Debug.LogError(
                "CoOp_Zombie requires a NetworkObject component."
            );

            Destroy(zombie);
            return false;
        }

        networkObject.Spawn();

        zombie.name = isBoss ? "Hospital_Boss" : "Zombie";

        if (isBoss)
        {
            CoOpZombieHealth health =
                zombie.GetComponent<CoOpZombieHealth>();

            ZombieAI ai = zombie.GetComponent<ZombieAI>();

            if (health != null)
                health.ConfigureStats(SurvivalBalance.Health(3, WavePlayerCount), SurvivalBalance.Reward(3));

            if (ai != null)
                ai.ConfigureBoss();

            Debug.Log("CO-OP BOSS SPAWNED!");
        }

        if (!isBoss) ConfigureVariant(zombie, true);
        netAlive.Value++;
        return true;
    }

    public void RegisterCoOpZombieKilled(int reward)
    {
        if (!IsServer || !IsSpawned)
            return;

        netAlive.Value = Mathf.Max(0, netAlive.Value - 1);
        netKills.Value++;
        netPoints.Value += Mathf.Max(0, reward);

        Debug.Log(
            $"CO-OP Kills: {netKills.Value} | Points: {netPoints.Value} | Zombies alive: {netAlive.Value}"
        );
    }

    // ---------------- VICTORY SCREEN ----------------

    private void ShowVictoryScreen(
        int waves,
        int kills,
        int score)
    {
        if (victoryShown)
            return;

        victoryShown = true;

        if (victoryPanel != null)
            victoryPanel.SetActive(false); // Results are drawn by the shared player HUD.
        else
            Debug.LogWarning(
                "Victory Panel is not assigned in WaveManager."
            );

        if (wavesCompletedText != null)
        {
            wavesCompletedText.text =
                "Waves Completed: " + waves + "/" + zombiesPerWave.Length;
        }

        if (zombiesEliminatedText != null)
        {
            zombiesEliminatedText.text =
                "Total Zombies Eliminated: " + kills;
        }

        if (finalScoreText != null)
        {
            finalScoreText.text =
                "Final Score: " + score;
        }

        PlayerHealth localPlayer = PlayerHealth.FindLocalPlayer();
        if (localPlayer != null) localPlayer.ApplyControls();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Survival complete. Results are ready.");
    }

    private bool returningToMenu;

    public void ReturnToMainMenu()
    {
        if (returningToMenu) return;
        returningToMenu = true;
        PlayerHealth localPlayer = PlayerHealth.FindLocalPlayer();
        if (localPlayer != null) localPlayer.ApplyControls();
        StopAllCoroutines();
        StartCoroutine(ReturnToMenuRoutine());
    }

    private IEnumerator ReturnToMenuRoutine()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (modeSelectionPanel != null) modeSelectionPanel.SetActive(false);
        if (multiplayerPanel != null) multiplayerPanel.SetActive(false);
        if (SessionManager.Instance != null)
        {
            var leave = SessionManager.Instance.LeaveGame();
            float deadline = Time.realtimeSinceStartup + 5f;
            while (!leave.IsCompleted && Time.realtimeSinceStartup < deadline)
                yield return null;
        }
        NetworkManager network = NetworkManager.Singleton;
        if (network != null)
        {
            if (network.IsListening) network.Shutdown();
            while (network.ShutdownInProgress) yield return null;
            Destroy(network.gameObject);
            yield return null;
        }
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void ConfigureVariant(GameObject zombie, bool networked)
    {
        int kind = SurvivalBalance.Kind(currentWave, zombiesToSpawn, zombiesPerWave.Length);
        float hp = SurvivalBalance.Health(kind, WavePlayerCount);
        int reward = SurvivalBalance.Reward(kind);
        if (networked)
        {
            var health = zombie.GetComponent<CoOpZombieHealth>();
            if (kind == 0) health?.ConfigureStats(hp, reward);
            else health?.ConfigureVariant(kind, hp, reward);
        }
        else
        {
            zombie.GetComponent<ZombieHealth>()?.ConfigureStats(hp, reward);
            if (kind != 0) zombie.GetComponent<ZombieAI>()?.ConfigureVariant(kind);
        }
    }

    // ---------------- SHARED HELPERS ----------------

    private Transform GetRandomSpawnPoint()
    {
        var indoor = new System.Collections.Generic.List<Transform>();
        var outdoor = new System.Collections.Generic.List<Transform>();
        var hiddenIndoor = new System.Collections.Generic.List<Transform>();
        var hiddenOutdoor = new System.Collections.Generic.List<Transform>();
        var players = FindObjectsByType<PlayerHealth>();
        var path = new UnityEngine.AI.NavMeshPath();
        foreach (var group in new[] { spawnPoints, indoorSpawnPoints })
        {
            if (group == null) continue;
            bool inside = group == indoorSpawnPoints;
            foreach (var point in group)
            {
                if (point == null) continue;
                bool reachable = false, tooClose = false, visible = false;
                foreach (var health in players)
                {
                    if (health.IsDead || !health.gameObject.activeInHierarchy || (IsSpawned && !health.IsSpawned)) continue;
                    if (Vector3.Distance(point.position, health.transform.position) < 10f) { tooClose = true; break; }
                    if (UnityEngine.AI.NavMesh.SamplePosition(health.transform.position, out var destination, 3f, UnityEngine.AI.NavMesh.AllAreas) &&
                        UnityEngine.AI.NavMesh.CalculatePath(point.position, destination.position, UnityEngine.AI.NavMesh.AllAreas, path) &&
                        path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete) reachable = true;
                    var camera = health.GetComponentInChildren<Camera>(true);
                    if (camera != null)
                    {
                        Vector3 target = point.position + Vector3.up;
                        Vector3 viewport = camera.WorldToViewportPoint(target);
                        if (viewport.z > 0 && viewport.x > 0 && viewport.x < 1 && viewport.y > 0 && viewport.y < 1 &&
                            !Physics.Linecast(camera.transform.position, target, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) visible = true;
                    }
                }
                if (tooClose || !reachable) continue;
                (inside ? indoor : outdoor).Add(point);
                if (!visible) (inside ? hiddenIndoor : hiddenOutdoor).Add(point);
            }
        }
        // Prefer concealed positions. Keep a distant reachable fallback so looking
        // across an open courtyard cannot prevent a wave from completing.
        if (hiddenIndoor.Count + hiddenOutdoor.Count > 0) { indoor = hiddenIndoor; outdoor = hiddenOutdoor; }
        var choices = indoor.Count > 0 && (outdoor.Count == 0 || Random.value < .5f) ? indoor : outdoor;
        // No unsafe fallback: the spawn loop retries without consuming an enemy.
        return choices.Count == 0 ? null : choices[Random.Range(0, choices.Count)];
    }

    // ---------------- NETWORK VALUE REFRESH ----------------

    private void RefreshNetworkValues()
    {
        currentWave = netWave.Value;
        zombiesAlive = netAlive.Value;
        totalKills = netKills.Value;
        points = netPoints.Value;
        completedWaves = netCompletedWaves.Value;
    }

    private void OnWaveChanged(int oldValue, int newValue)
    {
        currentWave = newValue;
    }

    private void OnAliveChanged(int oldValue, int newValue)
    {
        zombiesAlive = newValue;
    }

    private void OnKillsChanged(int oldValue, int newValue)
    {
        totalKills = newValue;
    }

    private void OnPointsChanged(int oldValue, int newValue)
    {
        points = newValue;
    }

    private void OnCompletedWavesChanged(int oldValue, int newValue)
    {
        completedWaves = newValue;
    }

}
