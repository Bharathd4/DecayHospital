using UnityEngine;

// Shared presentation for the local player in both game modes.
public class PlayerHealthUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public static PlayerHealthUI Local { get; private set; }
    public static string SurvivalRules =>
        "<b><color=#FFB847>CLEAR ALL 5 WAVES</color></b>\n" +
        "Enemies: 8 / 12 / 18 / 23 / 28 per wave.\n" +
        "Mixed enemies spawn indoors and outdoors; some guard rooms.\n" +
        "Walkers, runners and brutes attack at close range.\n" +
        "Runners arrive in wave 2, Brutes in wave 3.\n" +
        "Wave 5 includes the outdoor Poison Zombie boss.\n\n" +
        "<b><color=#FFB847>SOLO OR UP TO 4 PLAYERS</color></b>\n" +
        "Solo death or a full team wipe ends the run.\n" +
        "Co-op enemy health scales at each wave start.\n" +
        "Clearing a wave heals survivors; dead teammates return for the next wave.\n" +
        "Kill every enemy in wave 5 to win as a team.";

    public static string SupplyRules =>
        "<b><color=#FFB847>KILLS & AMMUNITION</color></b>\n" +
        $"Credits: Walker {SurvivalBalance.Reward(0)}, Runner {SurvivalBalance.Reward(1)}, Brute {SurvivalBalance.Reward(2)}, Boss {SurvivalBalance.Reward(3)}.\n" +
        $"Each kill restores up to {SurvivalBalance.KillHealing} health + {SurvivalBalance.KillAmmo} pistol round.\n" +
        "Pistol ammo tops up each wave. Both guns empty? Fire the pistol for 6 emergency rounds, once per wave.\n\n" +
        "<b><color=#FFB847>25-SECOND SUPPLY BREAK</color></b>\n" +
        $"Bonus: {SurvivalBalance.WeaponCost} credits after wave 1; {SurvivalBalance.BreakCredits} after later waves.\n" +
        $"Fennec + scope: {SurvivalBalance.WeaponCost} credits. Ammo: {SurvivalBalance.AmmoPack} rounds / {SurvivalBalance.AmmoCost}.\n" +
        $"Damage upgrades: {SurvivalBalance.FirstUpgradeCost}, then {SurvivalBalance.SecondUpgradeCost} credits; +10% each to both weapons (max 2).\n" +
        "Credits are personal; score is shared. Purchases last only this run.";

    public static string ControlsText => Application.platform == RuntimePlatform.Android
        ? "<b>TOUCH CONTROLS</b>  Hold arrows to move; drag the right half to look.\n" +
          "Use FIRE, JUMP, RELOAD and SWITCH. Fennec: SCOPE / INSPECT. LOOK SPEED adjusts sensitivity."
        : "<b>CONTROLS</b>  WASD: move   Mouse: look   Left click: fire   R: reload   Space: jump\n" +
          "1 / 2 / Q: weapon   Right mouse / V: Fennec scope   I: Fennec inspect   B: locker during breaks";

    public static string RulesText => SurvivalRules + "\n\n" + SupplyRules + "\n\n" + ControlsText;

    static readonly Color Ink = new Color(0.035f, 0.055f, 0.065f, 0.94f);
    static readonly Color Muted = new Color(0.66f, 0.73f, 0.76f);
    static readonly Color Amber = new Color(1f, 0.72f, 0.28f);
    static readonly Color Mint = new Color(0.4f, 0.87f, 0.66f);
    static readonly Color Red = new Color(1f, 0.32f, 0.3f);
    GUIStyle small, body, heading, number, button;
    float previousHealth = -1f, damageUntil, hitUntil, rewardUntil, bannerUntil, nextBossScan;
    int previousWave, previousCompleted;
    string reward, banner, bannerDetail;
    int rewardKills, rewardCredits, rewardAmmo; float rewardHealing, rewardStarted; bool bossReward;
    ZombieHealth soloBoss;
    CoOpZombieHealth coopBoss;
    GameObject mobileControls, localCrosshair, menuCrosshair;
    bool? previousCanAct;

    void OnEnable()
    {
        if (playerHealth == null) playerHealth = GetComponent<PlayerHealth>();
        previousHealth = -1f;
    }

    void OnDisable()
    {
        if (Local == this) Local = null;
    }

    public void ShowHit() { hitUntil = Time.unscaledTime + 0.16f; }
    public void ShowReward(int points, float healing, int ammo)
    {
        bool chain=Time.unscaledTime<rewardUntil;
        rewardKills=chain?rewardKills+1:1;rewardCredits=chain?rewardCredits+points:points;
        rewardHealing=chain?rewardHealing+healing:healing;rewardAmmo=chain?rewardAmmo+ammo:ammo;
        bossReward=(chain&&bossReward)||points>=SurvivalBalance.Reward(3);
        reward = $"+{rewardCredits} CREDITS";
        if(rewardHealing>0)reward+=$"   +{rewardHealing:0} HEALTH";
        if(rewardAmmo>0)reward+=$"   +{rewardAmmo} PISTOL AMMO";
        rewardStarted=Time.unscaledTime;rewardUntil=Time.unscaledTime+2.4f;
        hitUntil=Time.unscaledTime+.22f;
    }

    void Update()
    {
        if (playerHealth == null || !playerHealth.IsLocalPlayerHealth) return;
        Local = this;
        WaveManager manager = WaveManager.Instance;
        if (manager == null || !manager.RunActive) return;
        if (previousHealth >= 0f && playerHealth.CurrentHealth < previousHealth)
            damageUntil = Time.unscaledTime + 0.35f;
        previousHealth = playerHealth.CurrentHealth;
        if (manager.currentWave != previousWave)
        {
            previousWave = manager.currentWave;
            banner = $"WAVE {previousWave:00}";
            bannerDetail = previousWave == manager.zombiesPerWave.Length
                ? "FINAL WAVE  /  DEFEAT THE HOSPITAL BOSS" : "CLEAR EVERY ENEMY TO ADVANCE";
            bannerUntil = Time.unscaledTime + 2.5f;
        }
        if (manager.completedWaves > previousCompleted)
        {
            previousCompleted = manager.completedWaves;
            banner = "WAVE CLEARED";
            bannerDetail = "HEALTH RESTORED  /  PREPARE FOR THE NEXT WAVE";
            bannerUntil = Time.unscaledTime + 3f;
        }
        if (Time.unscaledTime >= nextBossScan)
        {
            nextBossScan = Time.unscaledTime + 0.4f;
            soloBoss = null; coopBoss = null;
            if (playerHealth.IsSpawned)
            {
                foreach (var zombie in FindObjectsByType<CoOpZombieHealth>())
                    if (zombie.IsSpawned && zombie.MaxHealth >= SurvivalBalance.BossHealth && zombie.CurrentHealth > 0f)
                    { coopBoss = zombie; break; }
            }
            else
            {
                foreach (var zombie in FindObjectsByType<ZombieHealth>())
                    if (zombie.MaxHealth >= SurvivalBalance.BossHealth && !zombie.IsDead) { soloBoss = zombie; break; }
            }
        }
        if (mobileControls == null)
        {
            MenuController menu = FindAnyObjectByType<MenuController>();
            if (menu != null) { mobileControls = menu.mobileControls; menuCrosshair = menu.crosshair; }
        }
        if (localCrosshair == null)
        {
            Camera camera = playerHealth.GetComponentInChildren<Camera>(true);
            Transform crosshair = camera != null ? camera.transform.Find("Overlay/Crosshair") : null;
            if (crosshair != null) localCrosshair = crosshair.gameObject;
        }
        if (previousCanAct != playerHealth.CanAct)
        {
            previousCanAct = playerHealth.CanAct;
            if (localCrosshair != null) localCrosshair.SetActive(playerHealth.CanAct);
            if (menuCrosshair != null) menuCrosshair.SetActive(playerHealth.CanAct && !playerHealth.IsSpawned);
        }
        if (mobileControls != null) mobileControls.SetActive(false); // Replaced by AndroidControls.
    }

    void PrepareStyles()
    {
        if (body != null) return;
        small = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold };
        body = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };
        heading = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold };
        number = new GUIStyle(GUI.skin.label) { fontSize = 27, fontStyle = FontStyle.Bold };
        button = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold };
    }

    static void Fill(Rect rect, Color color)
    {
        Color old = GUI.color; GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture); GUI.color = old;
    }

    void Label(Rect rect, string text, GUIStyle style, Color color, TextAnchor align = TextAnchor.MiddleLeft)
    {
        style.alignment = align; style.normal.textColor = color;
        GUI.Label(rect, text, style);
    }

    void Panel(Rect rect) { Fill(rect, Ink); Fill(new Rect(rect.x, rect.y, 3, rect.height), Amber); }

    void OnGUI()
    {
        if (playerHealth == null || !playerHealth.IsLocalPlayerHealth) return;
        WaveManager manager = WaveManager.Instance;
        if (manager == null || !manager.RunActive) return;
        PrepareStyles();
        Matrix4x4 old = GUI.matrix;
        // A single logical coordinate system keeps the layout consistent across resolutions.
        float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        float w = Screen.width / scale, h = Screen.height / scale;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);
        GUI.depth = -20;
        if (GameOverlay.IsOpen) { GUI.matrix=old; return; }
        if (manager.RunEnded || playerHealth.IsDead)
            DrawResults(manager, w, h);
        else
            DrawHUD(manager, w, h);
        GUI.matrix = old;
    }

    void DrawHUD(WaveManager manager, float w, float h)
    {
        Panel(new Rect(24, 24, 244, 64));
        Label(new Rect(42, 31, 220, 27), "DECAY", number, Color.white);
        Label(new Rect(43, 58, 220, 21), playerHealth.IsSpawned ? "HOSPITAL LOCKDOWN / CO-OP" : "HOSPITAL LOCKDOWN / SOLO", small, Muted);
        Panel(new Rect(w / 2 - 140, 24, 280, 64));
        Label(new Rect(w / 2 - 125, 27, 250, 30), $"WAVE {manager.currentWave:00} / {manager.zombiesPerWave.Length:00}", number, Amber, TextAnchor.MiddleCenter);
        Label(new Rect(w / 2 - 125, 57, 250, 23), $"{manager.zombiesAlive} ENEMIES ALIVE", small, Color.white, TextAnchor.MiddleCenter);
        Panel(new Rect(w - 268, 24, 244, 64));
        Label(new Rect(w - 250, 29, 214, 28), $"{manager.points:00000}  POINTS", body, Color.white, TextAnchor.MiddleRight);
        Label(new Rect(w - 250, 57, 214, 21), $"{manager.totalKills} KILLS" + (playerHealth.IsSpawned ? " / TEAM TOTAL" : ""), small, Muted, TextAnchor.MiddleRight);

        float healthFraction = Mathf.Clamp01(playerHealth.CurrentHealth / Mathf.Max(1f, playerHealth.maxHealth));
        Color healthColor = healthFraction <= .25f ? Red : healthFraction <= .5f ? Amber : Mint;
        // Keep the lower corners free for the existing touch movement and fire controls.
        float bottom = h - 100f;
        Panel(new Rect(w / 2 - 260, bottom, 244, 76));
        Label(new Rect(w / 2 - 242, bottom + 6, 110, 23), "VITALS", small, Muted);
        Label(new Rect(w / 2 - 135, bottom + 3, 98, 32), $"{playerHealth.CurrentHealth:0} / {playerHealth.maxHealth:0}", body, healthColor, TextAnchor.MiddleRight);
        Fill(new Rect(w / 2 - 242, bottom + 43, 208, 8), new Color(.15f,.2f,.22f));
        Fill(new Rect(w / 2 - 242, bottom + 43, 208 * healthFraction, 8), healthColor);
        Label(new Rect(w / 2 - 242, bottom + 54, 208, 18), healthFraction <= .25f ? "CRITICAL / ELIMINATE TO HEAL" : "HEALTH", small, healthFraction <= .25f ? Red : Muted);

        int ammo = 0, reserve = 0; bool reloading = false;
        PistolRaycast solo = playerHealth.GetComponentInChildren<PistolRaycast>(true);
        CoOpPistolRaycast coop = CoOpPistolRaycast.LocalInstance;
        if (playerHealth.IsSpawned && coop != null) { ammo = coop.CurrentAmmo; reserve = coop.ReserveAmmo; reloading = coop.IsReloading; }
        else if (solo != null) { ammo = solo.CurrentAmmo; reserve = solo.ReserveAmmo; reloading = solo.IsReloading; }
        var loadout = playerHealth.GetComponent<PlayerLoadout>();
        bool secondary = loadout != null && loadout.SecondarySelected;
        if (secondary) { ammo = loadout.Magazine; reserve = loadout.Reserve; reloading = loadout.Reloading; }
        Panel(new Rect(w / 2 + 16, bottom, 244, 76));
        Label(new Rect(w / 2 + 34, bottom + 4, 208, 22), secondary ? loadout.WeaponName + " / RESERVE" : "PISTOL / RESERVE", small, Muted);
        Label(new Rect(w / 2 + 34, bottom + 25, 208, 37), reloading ? "RELOADING..." : $"{ammo:00}  /  {reserve:000}", number, ammo == 0 ? Amber : Color.white);


        float bossHealth = coopBoss != null ? coopBoss.CurrentHealth : soloBoss != null ? soloBoss.CurrentHealth : 0f;
        float bossMax = coopBoss != null ? coopBoss.MaxHealth : soloBoss != null ? soloBoss.MaxHealth : 1f;
        if (bossHealth > 0)
        {
            Panel(new Rect(w / 2 - 230, 106, 460, 55));
            Label(new Rect(w / 2 - 212, 109, 424, 27), $"HOSPITAL BOSS                     {bossHealth:0} / {bossMax:0}", small, Amber);
            Fill(new Rect(w / 2 - 212, 142, 424, 6), new Color(.2f,.12f,.12f));
            Fill(new Rect(w / 2 - 212, 142, 424 * Mathf.Clamp01(bossHealth / bossMax), 6), Red);
        }
        if (Time.unscaledTime < bannerUntil)
        {
            Label(new Rect(0, h * .24f, w, 48), banner, heading, Amber, TextAnchor.MiddleCenter);
            Label(new Rect(0, h * .24f + 45, w, 28), bannerDetail, small, Color.white, TextAnchor.MiddleCenter);
        }
        if (GameOverlay.KillFeedback && Time.unscaledTime < rewardUntil)
        {
            float age=Time.unscaledTime-rewardStarted;
            float alpha=Mathf.Clamp01((rewardUntil-Time.unscaledTime)/.5f);
            float entrance=Mathf.Clamp01(age/.2f);
            float rise=GameOverlay.ReducedEffects?0:10f*(1-entrance)-Mathf.Min(age,1.5f)*4f;
            float cx=w/2-260,cy=h*.65f+rise;
            string badge=bossReward?"NIGHTMARE ENDED":rewardKills>=12?"HOSPITAL REAPER":rewardKills>=8?"UNSTOPPABLE":rewardKills>=5?"RAMPAGE":rewardKills==4?"RELENTLESS":rewardKills==3?"TRIPLE KILL":rewardKills==2?"DOUBLE KILL":"ELIMINATED";
            if(rewardKills>1)badge+=$"  /  {rewardKills}";
            Color prior=GUI.color;GUI.color=new Color(1,1,1,alpha);
            Matrix4x4 rewardMatrix=GUI.matrix;
            if(!GameOverlay.ReducedEffects)
                GUIUtility.ScaleAroundPivot(Vector2.one*(1f+.12f*Mathf.Sin(entrance*Mathf.PI)),new Vector2(w/2,cy+28));
            // Text-only feedback: a small shadow keeps it readable without covering the world.
            Label(new Rect(cx+1,cy+2,520,36),badge,number,new Color(0,0,0,.8f),TextAnchor.MiddleCenter);
            Label(new Rect(cx,cy,520,36),badge,number,bossReward||rewardKills>=3?Amber:Color.white,TextAnchor.MiddleCenter);
            Label(new Rect(cx+1,cy+37,520,25),reward,small,new Color(0,0,0,.8f),TextAnchor.MiddleCenter);
            Label(new Rect(cx,cy+35,520,25),reward,small,Mint,TextAnchor.MiddleCenter);
            GUI.matrix=rewardMatrix;
            GUI.color=prior;
        }
        if (Time.unscaledTime < hitUntil)
        {
            Matrix4x4 before = GUI.matrix;
            Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            GameObject dot = localCrosshair != null && localCrosshair.activeInHierarchy ? localCrosshair : menuCrosshair;
            if (dot != null && dot.activeInHierarchy && dot.transform is RectTransform rect)
            {
                Canvas canvas = dot.GetComponentInParent<Canvas>();
                Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(uiCamera, rect.TransformPoint(rect.rect.center));
                center = new Vector2(screen.x, Screen.height - screen.y);
            }
            // Rotate in screen pixels, independently of the HUD's scaling matrix.
            GUI.matrix = Matrix4x4.identity;
            GUIUtility.RotateAroundPivot(45f, center);
            float markerScale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            float radius = 12f * markerScale, gap = 5f * markerScale, thickness = Mathf.Max(1f, 2f * markerScale);
            Fill(new Rect(center.x-radius,center.y-thickness/2,radius-gap,thickness), Color.white);
            Fill(new Rect(center.x+gap,center.y-thickness/2,radius-gap,thickness), Color.white);
            Fill(new Rect(center.x-thickness/2,center.y-radius,thickness,radius-gap), Color.white);
            Fill(new Rect(center.x-thickness/2,center.y+gap,thickness,radius-gap), Color.white);
            GUI.matrix = before;
        }
        if (!GameOverlay.ReducedEffects && Time.unscaledTime < damageUntil)
        {
            Color flash = new Color(1f,.12f,.08f, .45f * (damageUntil-Time.unscaledTime)/.35f);
            Fill(new Rect(0,0,w,12),flash); Fill(new Rect(0,h-12,w,12),flash);
            Fill(new Rect(0,0,12,h),flash); Fill(new Rect(w-12,0,12,h),flash);
        }
    }

    void DrawResults(WaveManager manager, float w, float h)
    {
        bool won = manager.RunWon;
        bool waiting = playerHealth.IsDead && !manager.RunEnded;
        Fill(new Rect(0,0,w,h), new Color(.015f,.025f,.035f,.88f));
        float x = w / 2 - 320, y = h / 2 - 230;
        Panel(new Rect(x,y,640,460));
        Label(new Rect(x+32,y+22,576,26), "DECAY / HOSPITAL LOCKDOWN", small, Muted);
        Label(new Rect(x+32,y+64,576,52), waiting ? "HOLD ON, SURVIVOR" : won ? "HOSPITAL CLEARED" : "RUN ENDED", heading, waiting ? Amber : won ? Mint : Red);
        string detail = waiting
            ? "You are down. Surviving teammates can bring you back by clearing this wave. On the final wave, their victory is yours."
            : won ? "All five waves cleared. The hospital boss is defeated."
            : playerHealth.IsSpawned ? "The whole team has fallen. Regroup and try again." : "You fell before the hospital was cleared. Try another run.";
        Label(new Rect(x+32,y+126,576,80), detail, body, Color.white);
        Fill(new Rect(x+32,y+222,576,1),new Color(.25f,.3f,.33f));
        string[] captions = {"WAVES CLEARED", playerHealth.IsSpawned ? "TEAM KILLS" : "ZOMBIES ELIMINATED", playerHealth.IsSpawned ? "TEAM SCORE" : "FINAL SCORE"};
        string[] values = {$"{manager.completedWaves}/{manager.zombiesPerWave.Length}", manager.totalKills.ToString(), manager.points.ToString("00000")};
        for(int i=0;i<3;i++)
        {
            Label(new Rect(x+32+i*195,y+246,185,25),captions[i],small,Muted);
            Label(new Rect(x+32+i*195,y+274,185,44),values[i],heading,Color.white);
        }
        if (waiting)
            Label(new Rect(x+32,y+363,576,45), "NEXT WAVE / REVIVE WITH FULL HEALTH", small, Amber, TextAnchor.MiddleCenter);
        else if (manager.ReturningToMenu)
            Label(new Rect(x+32,y+363,576,45), "RETURNING TO MAIN MENU...", body, Muted, TextAnchor.MiddleCenter);
        else if (GUI.Button(new Rect(x+32,y+363,576,52), "RETURN TO MAIN MENU", button))
            manager.ReturnToMainMenu();
    }
}
