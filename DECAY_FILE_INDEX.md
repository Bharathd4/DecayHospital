# DECAY exact file index
Generated 15 November 2026. All paths relative to C:/Unity/DecayHospital. Line numbers refer to this snapshot.
## Scripts and declarations

### Assets/Art/Environment/Abandoned_Psychiatric_Hospitals/Script/Door.cs
- L15: private void Awake() => Initialize();
- L17: private void Initialize()
- L27: private void Update()
- L39: public void OpenAutomatically()
- L45: public static void OpenAllDoors()

### Assets/Editor/AndroidPreparation.cs
- L14: public static void Prepare()
- L56: public static void ConfigureInput()
- L75: public static void Build()

### Assets/Editor/WindowsReadiness.cs
- L15: static WindowsReadiness() { EditorApplication.delayCall += ApplyPending; }
- L16: static void ApplyPending()
- L26: public static void Prepare()

### Assets/Scripts/CoOpZombieHealth.cs
- L28: private NetworkVariable<float> networkMaxHealth = new NetworkVariable<float>(100f);
- L31: private readonly NetworkVariable<bool> useMelty = new NetworkVariable<bool>();
- L37: private readonly NetworkVariable<int> variant = new NetworkVariable<int>(0);
- L38: public void ConfigureVariant(int kind, float hp, int reward)
- L43: void VariantChanged(int before, int after) { if (after != 0) GetComponent<ZombieAI>()?.ConfigureVariant(after); }
- L44: public override void OnNetworkDespawn() { variant.OnValueChanged -= VariantChanged; if (isDead.Value) GetComponent<ZombieAppearance>()?.ShowDeath(); }
- L45: public override void OnNetworkSpawn()
- L59: public void ConfigureStats(float health, int reward)
- L72: public void TakeDamage(float damage, ulong attackerClientId)
- L87: private void Die(ulong attackerClientId)
- L135: private void ShowDeathClientRpc() => GetComponent<ZombieAppearance>()?.ShowDeath();
- L138: private void ConfirmHitClientRpc(ClientRpcParams target = default)
- L144: private void GiveKillerRewardClientRpc(

### Assets/Scripts/DPadTouch.cs
- L13: private void Awake()
- L18: public void OnPointerDown(PointerEventData eventData)
- L25: public void OnDrag(PointerEventData eventData)
- L31: public void OnPointerUp(PointerEventData eventData)
- L40: private void UpdateDirection(PointerEventData eventData)
- L60: private void ClearDirections()
- L68: private void OnDisable()

### Assets/Scripts/Gameplay/AndroidControls.cs
- L10: public static float LookMultiplier => PlayerPrefs.GetFloat("TouchLookSensitivity",1f);
- L12: static void StartControls(){if(Application.platform==RuntimePlatform.Android)new GameObject("Android Touch Controls").AddComponent<AndroidControls>();}
- L13: void Awake()
- L41: static RectTransform Rect(string name,Transform parent,Vector2 min,Vector2 max,Vector2 pos,Vector2 size)
- L43: static Text Label(Transform parent,string text,Vector2 pos,Vector2 size)
- L45: static RectTransform Box(string title,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size)
- L47: static void Icon(RectTransform parent,string symbol)
- L51: void Option(string text,float x,UnityAction action)
- L53: void Adjust(float delta){float value=Mathf.Clamp(LookMultiplier+delta,.5f,2f);PlayerPrefs.SetFloat("TouchLookSensitivity",value);sensitivity.text=$"LOOK SPEED {value:0.0}x";}
- L54: void Reload(){if(loadout!=null&&loadout.SecondarySelected)loadout.ReloadSecondary();else if(owner!=null&&owner.IsSpawned)CoOpPistolRaycast.LocalInstance?.ReloadWeapon();else owner?.GetComponentInChildren<Pistol
- L55: void ApplySafeArea(){lastSafe=Screen.safeArea;width=Screen.width;height=Screen.height;safe.anchorMin=new Vector2(lastSafe.xMin/width,lastSafe.yMin/height);safe.anchorMax=new Vector2(lastSafe.xMax/width,lastSafe
- L56: void Update()
- L64: void OnApplicationPause(bool paused){if(paused){combat.gameObject.SetActive(false);PlayerPrefs.Save();}}

### Assets/Scripts/Gameplay/CoOpPistolRaycast.cs
- L45: public override void OnNetworkSpawn()
- L68: public override void OnNetworkDespawn()
- L74: private void Update()
- L88: private void PrepareAmmoForNewWave()
- L111: public void Fire()
- L187: public void ReloadWeapon()
- L204: private IEnumerator ReloadRoutine()
- L227: public void AddAmmoReward(int amount)
- L238: private void RequestZombieDamageServerRpc(

### Assets/Scripts/Gameplay/EnvironmentBudget.cs
- L13: static void Boot(){var go=new GameObject("Environment Visual Budget");DontDestroyOnLoad(go);go.AddComponent<EnvironmentBudget>();}
- L14: void Awake(){SceneManager.sceneLoaded+=Loaded;}
- L15: void OnDestroy(){SceneManager.sceneLoaded-=Loaded;}
- L16: void Loaded(Scene scene,LoadSceneMode mode)
- L37: void Update()

### Assets/Scripts/Gameplay/FloatingJoystick.cs
- L12: public void OnInitializePotentialDrag(PointerEventData e){e.useDragThreshold=false;}
- L13: public void OnPointerDown(PointerEventData e)
- L20: public void OnDrag(PointerEventData e){if(e.pointerId==pointer)Move(e);}
- L21: void Move(PointerEventData e)
- L28: public void OnPointerUp(PointerEventData e){if(e.pointerId==pointer)Clear();}
- L29: void Clear(){pointer=int.MinValue;MobileInput.SetJoystick(Vector2.zero);if(ring!=null)ring.gameObject.SetActive(false);}
- L30: void OnDisable(){Clear();}
- L31: void OnApplicationFocus(bool focus){if(!focus)Clear();}

### Assets/Scripts/Gameplay/FPSMovement.cs
- L30: private void OnApplicationFocus(bool focused) { if (focused) lookReadyAt = Time.unscaledTime + .25f; }
- L32: private void Awake()
- L43: private void Start()
- L62: private void Update()
- L71: private void HandleMovement()
- L116: private void UpdateWalkingAnimation()
- L134: private void HandleCameraLook()
- L160: private void ApplyLook(float lookX, float lookY)
- L172: private void HandleCursor()

### Assets/Scripts/Gameplay/GameOverlay.cs
- L10: public static bool IsOpen => Instance != null && (Instance.open || Instance.leaving);
- L11: public static bool BlockInput => IsOpen || (Instance != null && Time.unscaledTime < Instance.inputReady);
- L12: public static float MouseMultiplier => PlayerPrefs.GetFloat("Decay.Mouse",1f);
- L13: public static bool ReducedEffects => PlayerPrefs.GetInt("Decay.ReducedEffects",0)==1;
- L14: public static bool KillFeedback => PlayerPrefs.GetInt("Decay.KillFeedback",1)==1;
- L18: static readonly Color Ink=new Color(.025f,.045f,.05f,.98f), Amber=new Color(1,.72f,.28f), Muted=new Color(.68f,.76f,.77f);
- L20: static void Create(){if(Instance==null)new GameObject("DECAY Field Manual").AddComponent<GameOverlay>();}
- L21: void Awake(){if(Instance!=null){Destroy(gameObject);return;}Instance=this;DontDestroyOnLoad(gameObject);AudioListener.volume=PlayerPrefs.GetFloat("Decay.Volume",1f);}
- L22: void OnDestroy(){if(observed!=null){observed.OnClientDisconnectCallback-=Disconnected;observed.OnClientStopped-=ClientStopped;}if(Instance==this)Instance=null;}
- L23: void Update()
- L38: public void Open(int page=0)
- L47: public void Close()
- L53: void Disconnected(ulong id)
- L59: void ClientStopped(bool wasHost) { if(!wasHost&&!leaving&&networkRun)BeginLeave("Connection to the host ended. Returning to main menu..."); }
- L60: public void BeginLeave(string message="Returning to main menu...")
- L65: IEnumerator Leave()
- L74: static void Fill(Rect r,Color color){Color old=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
- L75: void Styles(){if(title!=null)return;title=new GUIStyle(GUI.skin.label){fontSize=32,fontStyle=FontStyle.Bold};heading=new GUIStyle(GUI.skin.label){fontSize=22,fontStyle=FontStyle.Bold};body=new GUIStyle(GUI.skin
- L76: void Text(Rect r,string text,GUIStyle style,Color color){style.normal.textColor=color;GUI.Label(r,text,style);}
- L77: void Card(Rect r,string label,string text){Fill(r,new Color(.055f,.08f,.085f));Fill(new Rect(r.x,r.y,3,r.height),Amber);Text(new Rect(r.x+18,r.y+12,r.width-36,32),label,heading,Amber);Text(new Rect(r.x+18,r.y+5
- L78: void OnGUI()
- L107: void Settings(float x,float y)

### Assets/Scripts/Gameplay/MobileGraphics.cs
- L23: static void Boot()
- L30: void Awake()
- L42: void OnDestroy() { SceneManager.sceneLoaded -= Loaded; }
- L43: void Loaded(Scene scene, LoadSceneMode mode)
- L72: public static void ConfigureCamera(Camera camera)
- L80: void Update()

### Assets/Scripts/Gameplay/MobileLookAreaTouch.cs
- L11: public void OnInitializePotentialDrag(PointerEventData eventData) { eventData.useDragThreshold = false; }
- L13: public void OnPointerDown(PointerEventData eventData)
- L19: public void OnDrag(PointerEventData eventData)
- L27: public void OnPointerUp(PointerEventData eventData)
- L35: public static void AddDelta(Vector2 delta) { lookDelta += delta * (720f / Mathf.Max(1, Screen.height)) * AndroidControls.LookMultiplier; }
- L37: public static Vector2 ConsumeLookDelta()
- L44: private void OnDisable()

### Assets/Scripts/Gameplay/PistolRaycast.cs
- L47: private void Awake()
- L58: private void Start()
- L73: private void OnDestroy()
- L79: private void Update()
- L90: private void PrepareAmmoForNewWave()
- L115: public void Fire()
- L185: public void ReloadWeapon()
- L204: private IEnumerator ReloadRoutine()
- L232: public void AddAmmoReward(int amount)
- L248: public void AddAmmoForWave(int amount)
- L260: private void UpdateAmmoUI()

### Assets/Scripts/Gameplay/PlayerArrival.cs
- L7: static Vector3 origin = new Vector3(27.94291f, .18f, -.733f);
- L8: static Quaternion facing = Quaternion.Euler(0f, -90f, 0f);
- L9: public static void Configure(Transform entrance)
- L16: public static void Place(Transform player, int slot)

### Assets/Scripts/Gameplay/PlayerHealth.cs
- L7: private readonly NetworkVariable<float> networkHealth = new NetworkVariable<float>(100f);
- L14: public bool CanAct => !IsDead && !(WaveManager.Instance != null && WaveManager.Instance.RunEnded);
- L16: private void Awake() { soloHealth = maxHealth; }
- L18: public override void OnNetworkSpawn()
- L26: public override void OnNetworkDespawn()
- L31: private void OnHealthChanged(float previous, float current) { ApplyControls(); }
- L33: public void TakeDamage(float damage)
- L39: public void Heal(float amount)
- L45: public void RestoreFullHealth()
- L52: public void ReviveForNextWave()
- L58: private void SetHealth(float value)
- L66: public void ApplyControls()
- L92: public static PlayerHealth FindLocalPlayer()

### Assets/Scripts/Gameplay/PlayerHealthUI.cs
- L40: static readonly Color Ink = new Color(0.035f, 0.055f, 0.065f, 0.94f);
- L41: static readonly Color Muted = new Color(0.66f, 0.73f, 0.76f);
- L42: static readonly Color Amber = new Color(1f, 0.72f, 0.28f);
- L43: static readonly Color Mint = new Color(0.4f, 0.87f, 0.66f);
- L44: static readonly Color Red = new Color(1f, 0.32f, 0.3f);
- L55: void OnEnable()
- L61: void OnDisable()
- L66: public void ShowHit() { hitUntil = Time.unscaledTime + 0.16f; }
- L67: public void ShowReward(int points, float healing, int ammo)
- L80: void Update()
- L140: void PrepareStyles()
- L150: static void Fill(Rect rect, Color color)
- L156: void Label(Rect rect, string text, GUIStyle style, Color color, TextAnchor align = TextAnchor.MiddleLeft)
- L162: void Panel(Rect rect) { Fill(rect, Ink); Fill(new Rect(rect.x, rect.y, 3, rect.height), Amber); }
- L164: void OnGUI()
- L184: void DrawHUD(WaveManager manager, float w, float h)
- L286: void DrawResults(WaveManager manager, float w, float h)

### Assets/Scripts/Gameplay/PlayerLoadout.cs
- L8: public int UpgradeCost => SurvivalBalance.UpgradePrice(DamageLevel);
- L22: void SetAmmo(int loaded, int spare) {
- L37: public bool Reloading => (IsSpawned ? reloadEnd.Value : soloReloadEnd) > 0;
- L38: public float DamageMultiplier => SurvivalBalance.DamageMultiplier(DamageLevel);
- L57: void Awake()
- L64: public void AwardCredits(int amount)
- L70: void Update()
- L107: public void ToggleTouchScope() { if (IsLocal && health.CanAct && !ShopOpen && SecondarySelected) mobileAim = !mobileAim; }
- L108: public void InspectWeapon() { if (IsLocal && health.CanAct && !ShopOpen && SecondarySelected && !Reloading && Time.time >= equipReadyAt) PlayClip("inspect"); }
- L109: public void CloseLocker() { if(ShopOpen)SetShop(false); }
- L110: void SetShop(bool open)
- L118: public void Select(bool secondary) => SelectSlot(secondary ? 2 : 1);
- L119: public void CycleWeapon() => Select(!SecondarySelected);
- L120: public void SelectSlot(int slot)
- L136: public void Purchase(int item)
- L143: void PurchaseAuthoritative(int item)
- L164: void PurchaseReceiptClientRpc(string receipt)
- L169: void DrawLockerRow(float x, float y, int item, string title, string detail, int price, string unavailable)
- L187: void DrawLocker(float w, float h, WaveManager manager)
- L216: public void FireSecondary()
- L232: void FireAuthoritative(Vector3 origin, Vector3 direction)
- L249: public void ReloadSecondary()
- L263: void Notice(string text) { notice = text; noticeUntil = Time.unscaledTime + 3f; }
- L264: void UpdateVisual()
- L308: void PlayClip(string clip)
- L317: public override void OnDestroy()
- L323: void OnGUI()

### Assets/Scripts/Gameplay/SurvivalBalance.cs
- L16: public static int Kind(int wave, int remaining, int finalWave)
- L22: public static float Health(int kind, int players = 1)
- L28: public static int Reward(int kind) => kind == 3 ? 400 : kind == 2 ? 90 : kind == 1 ? 50 : 40;
- L29: public static float DamageMultiplier(int level) => 1f + Math.Max(0, Math.Min(MaxUpgrades, level)) * UpgradeStep;
- L30: public static int UpgradePrice(int level) => level == 0 ? FirstUpgradeCost : SecondUpgradeCost;
- L31: public static int PistolWaveTarget(int wave, int count, int finalWave, int players)

### Assets/Scripts/Gameplay/TouchControlIcon.cs
- L7: void Line(VertexHelper v,Vector2 a,Vector2 b,float width=2.5f)
- L12: void L(VertexHelper v,float x,float y,float a,float b){Line(v,new Vector2(x,y),new Vector2(a,b));}
- L13: void Circle(VertexHelper v,float r,float start=0,float end=360){for(float a=start;a<end;a+=12){float b=Mathf.Min(a+12,end);Line(v,new Vector2(Mathf.Cos(a*Mathf.Deg2Rad),Mathf.Sin(a*Mathf.Deg2Rad))*r,new Vector2
- L14: protected override void OnPopulateMesh(VertexHelper v)

### Assets/Scripts/Gameplay/UpgradeShop.cs
- L3: public class UpgradeShop : MonoBehaviour { void Awake() { enabled = false; } }

### Assets/Scripts/Gameplay/WaveManager.cs
- L43: private readonly NetworkVariable<double> supplyUntil = new NetworkVariable<double>(0);
- L45: public float SupplySeconds => Mathf.Max(0f, (float)((IsSpawned ? supplyUntil.Value - NetworkManager.ServerTime.Time : soloSupplyUntil - Time.timeAsDouble)));
- L47: private IEnumerator SupplyBreak()
- L58: private readonly NetworkVariable<int> wavePlayerCount = new NetworkVariable<int>(1);
- L64: private readonly NetworkVariable<bool> netDefeated = new NetworkVariable<bool>(false);
- L66: public bool RunActive => soloStarted || (IsSpawned && netWave.Value > 0);
- L71: private void CheckForDefeat()
- L111: private void Awake()
- L122: private void Start()
- L142: public override void OnDestroy()
- L149: private void Update()
- L156: public override void OnNetworkSpawn()
- L167: public override void OnNetworkDespawn()
- L179: public void StartSoloWaves()
- L212: private IEnumerator SoloWaveRoutine()
- L261: private bool SpawnSoloZombie()
- L298: public void RegisterZombieKilled(int reward = 100)
- L318: public void StartCoOpWaves()
- L361: private IEnumerator CoOpWaveRoutine()
- L421: private void ShowCoOpVictoryClientRpc(
- L435: private bool SpawnCoOpZombie()
- L487: public void RegisterCoOpZombieKilled(int reward)
- L503: private void ShowVictoryScreen(
- L550: public void HostLeavingClientRpc()
- L555: public void ReturnToMainMenu()
- L566: private IEnumerator ReturnToMenuRoutine()
- L593: private void ConfigureVariant(GameObject zombie, bool networked)
- L614: private bool TryGetSpawnPosition(bool boss, out Vector3 point)
- L622: private void RefreshNetworkValues()
- L631: private void OnWaveChanged(int oldValue, int newValue)
- L636: private void OnAliveChanged(int oldValue, int newValue)
- L641: private void OnKillsChanged(int oldValue, int newValue)
- L646: private void OnPointsChanged(int oldValue, int newValue)
- L651: private void OnCompletedWavesChanged(int oldValue, int newValue)

### Assets/Scripts/Gameplay/ZombieAI.cs
- L44: private void Awake()
- L56: private void Start()
- L71: private void ApplyMovementSettings()
- L89: private bool IsMultiplayer()
- L95: private void RefreshTarget()
- L152: public void ConfigureVariant(int kind)
- L176: public void ConfigureBoss()
- L185: private void Update()
- L282: private void CheckIfStuck()
- L320: private void FacePlayer()
- L337: private void AttackPlayer()

### Assets/Scripts/Gameplay/ZombieAppearance.cs
- L23: void Awake()
- L36: void LateUpdate()
- L83: void Setup(string wanted)
- L136: void Play(string regular, string boss, bool restart = false)
- L143: public void ShowDeath()

### Assets/Scripts/Gameplay/ZombieGrounding.cs
- L13: public void Configure(Transform root) { owner = root; calibrated = false; }
- L14: void LateUpdate()
- L41: public static bool TryGround(Vector3 position, Transform owner, RaycastHit[] buffer, out RaycastHit ground)
- L55: public static float MeshBottom(Transform root)

### Assets/Scripts/Gameplay/ZombieHealth.cs
- L22: private void Awake()
- L28: public void ConfigureStats(float health, int reward)
- L37: public void TakeDamage(float damage)
- L49: private void Die()

### Assets/Scripts/Gameplay/ZombieSpawnSampler.cs
- L12: public ZombieSpawnSampler(Transform[] outdoorSeeds, Transform[] indoorSeeds)
- L39: static void AddSeeds(Transform[] seeds,List<Vector3> pool)
- L44: static bool Clear(Vector3 p,float height,float radius) => !Physics.CheckCapsule(p+Vector3.up*(radius+.08f),p+Vector3.up*(height-radius),radius,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
- L46: public bool TryChoose(bool boss,PlayerHealth[] players,bool networked,out Vector3 position)

### Assets/Scripts/MobileFireButton.cs
- L12: public void OnDrag(PointerEventData data) { if (held && data.pointerId == pointer) MobileLookAreaTouch.AddDelta(data.delta); }
- L14: private void Update()
- L20: private void OnDisable() { held = false; pointer = int.MinValue; }
- L22: public void OnPointerDown(PointerEventData eventData)
- L43: public void OnPointerUp(PointerEventData eventData)

### Assets/Scripts/MobileJumpButton.cs
- L6: public void Jump()

### Assets/Scripts/Networking/MultiplayerMenuController.cs
- L17: private void Start()
- L22: private void SetMobileControls(bool show)
- L34: public async void CreateRoom()
- L57: public async void JoinRoom()
- L96: private IEnumerator WaitForClientConnection()
- L139: public async void StartSurvival()
- L192: private IEnumerator WaitForWaveManager(

### Assets/Scripts/Networking/SessionManager.cs
- L16: private void Awake()
- L29: private async Task InitializeServices()
- L38: public async Task LeaveGame()
- L47: public async Task<string> CreateGame()
- L68: public async Task<bool> JoinGame(string joinCode)
- L89: public async Task<bool> StartGame()

### Assets/Scripts/Player/MobileDPadButton.cs
- L9: public void OnPointerExit(PointerEventData eventData) { OnPointerUp(eventData); }
- L11: public void OnPointerDown(PointerEventData eventData)
- L18: public void OnPointerUp(PointerEventData eventData)
- L25: private void OnDisable()

### Assets/Scripts/Player/MobileInput.cs
- L14: public static void SetJoystick(Vector2 value){joystick=Vector2.ClampMagnitude(value,1f);}
- L33: public static void SetDirection(
- L45: public static void PressJump()
- L50: public static bool ConsumeJump()
- L57: public void ResetInput()

### Assets/Scripts/Player/NetworkPlayerSetup.cs
- L12: public override void OnNetworkSpawn()

### Assets/Scripts/Player/TeammateBody.cs
- L10: public void Build(int colourIndex)
- L33: void LateUpdate()
- L42: void OnDestroy(){Destroy(uniform);Destroy(dark);Destroy(visor);}

### Assets/Scripts/UI/MenuController.cs
- L22: private void Start()
- L55: private static void Place(RectTransform rect, Transform parent, Vector2 min, Vector2 max)
- L63: private void StyleBriefing()
- L125: private TMPro.TextMeshProUGUI AddLabel(Transform parent, string content, Vector2 min, Vector2 max, int size)
- L137: private void MenuCard(GameObject panel)
- L145: private void StyleButton(UnityEngine.UI.Button button, GameObject panel, string label, Vector2 min, Vector2 max)
- L155: private void StyleModeAndLobby()
- L194: private async void BackFromMultiplayer()
- L200: private void Update()
- L211: private void SetGameplayActive(bool active)
- L217: private void SetMobileControls(bool show)
- L228: public void ShowOverview()
- L234: public void ContinueToModeSelection()
- L240: public void ShowModeSelection()
- L245: public void PlaySinglePlayer()
- L269: public void OpenMultiplayer()
- L281: public void BackToIntro()
- L291: public void BackToMainMenu()
- L297: public void ExitGameplayToMainMenu()

## Runtime resource files
- Assets/Resources/Enemies/Blackcrab_sheet.mat
- Assets/Resources/Enemies/Hazmat.prefab
- Assets/Resources/Enemies/Hazmat_attack01.anim
- Assets/Resources/Enemies/Hazmat_damage.anim
- Assets/Resources/Enemies/Hazmat_idle01.anim
- Assets/Resources/Enemies/Hazmat_walk01.anim
- Assets/Resources/Enemies/Melty.prefab
- Assets/Resources/Enemies/Melty_attack01.anim
- Assets/Resources/Enemies/Melty_attack02.anim
- Assets/Resources/Enemies/Melty_caution.anim
- Assets/Resources/Enemies/Melty_damage.anim
- Assets/Resources/Enemies/Melty_death.anim
- Assets/Resources/Enemies/Melty_Default Take.anim
- Assets/Resources/Enemies/Melty_down.anim
- Assets/Resources/Enemies/Melty_eat.anim
- Assets/Resources/Enemies/Melty_idle01.anim
- Assets/Resources/Enemies/Melty_idle02.anim
- Assets/Resources/Enemies/Melty_on_all_four_A.anim
- Assets/Resources/Enemies/Melty_on_all_four_B.anim
- Assets/Resources/Enemies/Melty_on_all_four_eat.anim
- Assets/Resources/Enemies/Melty_run.anim
- Assets/Resources/Enemies/Melty_walk01.anim
- Assets/Resources/Enemies/Melty_walk02.anim
- Assets/Resources/Enemies/MeltySkin.mat
- Assets/Resources/Enemies/Poison.prefab
- Assets/Resources/Enemies/Poison_FireWalk.anim
- Assets/Resources/Enemies/Poison_FlinchC.anim
- Assets/Resources/Enemies/Poison_FlinchL.anim
- Assets/Resources/Enemies/Poison_FlinchR.anim
- Assets/Resources/Enemies/Poison_headcrab2Leap.anim
- Assets/Resources/Enemies/Poison_Idle01.anim
- Assets/Resources/Enemies/Poison_melee_01.anim
- Assets/Resources/Enemies/Poison_ragdoll.anim
- Assets/Resources/Enemies/Poison_refpose.anim
- Assets/Resources/Enemies/Poison_releasecrab.anim
- Assets/Resources/Enemies/Poison_Run.anim
- Assets/Resources/Enemies/Poison_Throw.anim
- Assets/Resources/Enemies/Poison_ThrowWarning.anim
- Assets/Resources/Enemies/Poison_Walk.anim
- Assets/Resources/Enemies/PoisonZombie_sheet.mat
- Assets/Resources/Enemies/Skeleton.prefab
- Assets/Resources/Enemies/Skeleton_attack01.anim
- Assets/Resources/Enemies/Skeleton_damage.anim
- Assets/Resources/Enemies/Skeleton_idle01.anim
- Assets/Resources/Enemies/Skeleton_walk01.anim
- Assets/Resources/UnityPlayerAccountSettings.asset
- Assets/Resources/Weapons/Fennec_draw_first.anim
- Assets/Resources/Weapons/Fennec_fire.anim
- Assets/Resources/Weapons/Fennec_idle.anim
- Assets/Resources/Weapons/Fennec_inspect.anim
- Assets/Resources/Weapons/Fennec_reload.anim
- Assets/Resources/Weapons/Fennec_reload_empty.anim
- Assets/Resources/Weapons/PistolRebuilt/Glock_Mat.mat
- Assets/Resources/Weapons/PistolRebuilt/Pistol.controller
- Assets/Resources/Weapons/PistolRebuilt/Pistol.prefab
- Assets/Resources/Weapons/PistolRebuilt/Tex_0011_1.mat
- Assets/Resources/Weapons/PistolRebuilt/Tex_0012_1.mat
- Assets/Resources/Weapons/ScopedFennec.prefab

## Source models and animation controllers
- Assets/Art/Enemies/Hazmat/source/ZombieCompleteAnimations.fbx
- Assets/Art/Enemies/Melty/scene.gltf
- Assets/Art/Enemies/Poison/source/poison.fbx
- Assets/Art/Enemies/Skeleton/source/Skeleton - low tier enemy.glb
- Assets/Art/Weapons/Fennec/Fennec.fbx
- Assets/Art/Weapons/PistolRebuilt/source/Pistol_FP.fbx
- Assets/Characters/Weapons/FPS_Weapon/Pistol_FP.fbx
- Assets/Characters/Weapons/FPS_Weapon/Pistol_FP_Controller.controller
- Assets/Characters/Weapons/mw-2019-fennec-vipers-gmod-mw-base/source/0.fbx
- Assets/Characters/Weapons/mw-2019-fennec-vipers-gmod-mw-base/source/Fennec_Hands_Controller.controller
- Assets/Characters/Zombie/Zombie Walk.fbx
- Assets/Characters/Zombie/ZombieAnimator.controller

## Attribution files
- Assets/TextMesh Pro/Examples & Extras/Fonts/Roboto-Bold - License.txt
- Assets/Art/Enemies/CREDITS.md
- Assets/Art/Weapons/Fennec/ATTRIBUTION.txt
- Assets/Art/Enemies/Melty/license.txt

## Exact package manifest
{
  "dependencies": {
    "com.unity.ai.navigation": "2.0.16",
    "com.unity.collab-proxy": "2.13.6",
    "com.unity.ide.rider": "3.1.0",
    "com.unity.ide.visualstudio": "2.0.28",
    "com.unity.inputsystem": "1.20.1",
    "com.unity.netcode.gameobjects": "2.13.3",
    "com.unity.render-pipelines.universal": "17.6.0",
    "com.unity.services.multiplayer": "2.4.1",
    "com.unity.ugui": "2.6.0",
    "com.unity.modules.accessibility": "1.0.0",
    "com.unity.modules.adaptiveperformance": "1.0.0",
    "com.unity.modules.ai": "1.0.0",
    "com.unity.modules.androidjni": "1.0.0",
    "com.unity.modules.animation": "1.0.0",
    "com.unity.modules.assetbundle": "1.0.0",
    "com.unity.modules.audio": "1.0.0",
    "com.unity.modules.cloth": "1.0.0",
    "com.unity.modules.director": "1.0.0",
    "com.unity.modules.imageconversion": "1.0.0",
    "com.unity.modules.imgui": "1.0.0",
    "com.unity.modules.jsonserialize": "1.0.0",
    "com.unity.modules.particlesystem": "1.0.0",
    "com.unity.modules.physics": "1.0.0",
    "com.unity.modules.physics2d": "1.0.0",
    "com.unity.modules.physicscore2d": "1.0.0",
    "com.unity.modules.screencapture": "1.0.0",
    "com.unity.modules.terrain": "1.0.0",
    "com.unity.modules.terrainphysics": "1.0.0",
    "com.unity.modules.tetgen": "1.0.0",
    "com.unity.modules.tilemap": "1.0.0",
    "com.unity.modules.timelinefoundation": "1.0.0",
    "com.unity.modules.ui": "1.0.0",
    "com.unity.modules.uielements": "1.0.0",
    "com.unity.modules.umbra": "1.0.0",
    "com.unity.modules.unityanalytics": "1.0.0",
    "com.unity.modules.unitywebrequest": "1.0.0",
    "com.unity.modules.unitywebrequestassetbundle": "1.0.0",
    "com.unity.modules.unitywebrequestaudio": "1.0.0",
    "com.unity.modules.unitywebrequesttexture": "1.0.0",
    "com.unity.modules.unitywebrequestwww": "1.0.0",
    "com.unity.modules.vectorgraphics": "1.0.0",
    "com.unity.modules.vehicles": "1.0.0",
    "com.unity.modules.video": "1.0.0",
    "com.unity.modules.wind": "1.0.0",
    "com.unity.modules.xr": "1.0.0",
    "com.unity.cloud.gltfast": "6.21.0"
  }
}
