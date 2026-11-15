using UnityEngine;
using Unity.Netcode;

// Purchases and secondary ammunition are authoritative on the host.
public class PlayerLoadout : NetworkBehaviour
{
    public const int WeaponCost = SurvivalBalance.WeaponCost, AmmoCost = SurvivalBalance.AmmoCost;
    public int UpgradeCost => SurvivalBalance.UpgradePrice(DamageLevel);
    readonly NetworkVariable<int> credits = new NetworkVariable<int>(0);
    readonly NetworkVariable<bool> unlocked = new NetworkVariable<bool>(false);
    readonly NetworkVariable<int> upgrades = new NetworkVariable<int>(0);
    readonly NetworkVariable<int> magazine = new NetworkVariable<int>(20);
    readonly NetworkVariable<int> reserve = new NetworkVariable<int>(SurvivalBalance.FennecStartingReserve);
    readonly NetworkVariable<bool> selected = new NetworkVariable<bool>(false);
    readonly NetworkVariable<double> reloadEnd = new NetworkVariable<double>(0);
    public string WeaponName => SecondarySelected ? "FENNEC" : "PISTOL";
    public bool HasSecondaryAmmo => Unlocked && Magazine + Reserve > 0;
    int Capacity => 20;
    int FennecReserve => IsSpawned ? reserve.Value : soloReserve;
    float ShotDelay => SurvivalBalance.FireInterval;
    float ReloadDuration => Magazine == 0 ? EmptyReloadSeconds : ReloadSeconds;
    void SetAmmo(int loaded, int spare) {
        if(IsSpawned){magazine.Value=loaded;reserve.Value=spare;}else{soloMagazine=loaded;soloReserve=spare;}
    }
    int soloCredits, soloUpgrades, soloMagazine = 20, soloReserve = SurvivalBalance.FennecStartingReserve;
    bool soloUnlocked, soloSelected;
    double soloReloadEnd;
    float nextShot, serverNextShot, baseFov;
    bool previousSupply, aiming, mobileAim;
    public bool ShopOpen { get; private set; }
    public int Credits => IsSpawned ? credits.Value : soloCredits;
    public int DamageLevel => IsSpawned ? upgrades.Value : soloUpgrades;
    public bool Unlocked => IsSpawned ? unlocked.Value : soloUnlocked;
    public bool SecondarySelected => IsSpawned ? selected.Value : soloSelected;
    public int Magazine => IsSpawned ? magazine.Value : soloMagazine;
    public int Reserve => FennecReserve;
    public bool Reloading => (IsSpawned ? reloadEnd.Value : soloReloadEnd) > 0;
    public float DamageMultiplier => SurvivalBalance.DamageMultiplier(DamageLevel);
    public bool Aiming => aiming;
    public bool IsLocal => health != null && health.IsLocalPlayerHealth;
    double Now => IsSpawned ? NetworkManager.ServerTime.Time : Time.timeAsDouble;
    PlayerHealth health;
    Camera view;
    GameObject pistolVisual, secondaryVisual;
    Animation weaponAnimation;
    Renderer[] secondaryRenderers;
    Texture2D scopeMask;
    string notice = "";
    float noticeUntil;
    string purchaseReceipt = "Choose an item below. Credits are deducted only when you buy.";
    bool lastVisualSelection;
    float equipReadyAt;
    bool wasReloading;
    bool reloadWasEmpty;
    const float ReloadSeconds = 4.05f, EmptyReloadSeconds = 4.42f;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
        view = GetComponentInChildren<Camera>(true);
        if (view != null) baseFov = view.fieldOfView;
    }

    public void AwardCredits(int amount)
    {
        if (amount <= 0 || (IsSpawned && !IsServer)) return;
        if (IsSpawned) credits.Value += amount; else soloCredits += amount;
    }

    void Update()
    {
        if ((!IsSpawned || IsServer) && Reloading && Now >= (IsSpawned ? reloadEnd.Value : soloReloadEnd))
        {
            int take = Mathf.Min(Capacity - Magazine, Reserve);
            SetAmmo(Magazine + take, Reserve - take);
            if(IsSpawned)reloadEnd.Value=0;else soloReloadEnd=0;
        }
        if (!IsLocal || view == null) return;
        var manager = WaveManager.Instance;
        if (manager == null || !manager.RunActive) return;
        bool supply = manager.SupplyAvailable;
        if (supply && !previousSupply && health.CanAct) SetShop(true);
        if (!supply && ShopOpen) SetShop(false);
        previousSupply = supply;
        if (!health.CanAct) { if (ShopOpen) SetShop(false); mobileAim = false; }
        if (!GameOverlay.BlockInput && health.CanAct && supply && Input.GetKeyDown(KeyCode.B)) SetShop(!ShopOpen);
        if (ShopOpen && Input.GetKeyDown(KeyCode.Escape)) SetShop(false);
        if (health.CanAct && !ShopOpen && !GameOverlay.BlockInput)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) Select(false);
            if (Input.GetKeyDown(KeyCode.Alpha2)) Select(true);
            if (Input.GetKeyDown(KeyCode.Q)) CycleWeapon();
            if (Input.GetKeyDown(KeyCode.V)) mobileAim = !mobileAim;
            if (SecondarySelected)
            {
                if (!Application.isMobilePlatform && Input.GetMouseButton(0)) FireSecondary();
                if (Input.GetKeyDown(KeyCode.R)) ReloadSecondary();
                if (Input.GetKeyDown(KeyCode.I) && !Reloading && Time.time >= equipReadyAt) PlayClip("inspect");
            }
        }
        aiming = !GameOverlay.BlockInput && health.CanAct && !ShopOpen && SecondarySelected && !Reloading && Time.time >= equipReadyAt &&
            (mobileAim || (!Application.isMobilePlatform && Input.GetMouseButton(1)));
        view.fieldOfView = Mathf.Lerp(view.fieldOfView, aiming ? baseFov / 3f : baseFov, Time.unscaledDeltaTime * 16f);
        UpdateVisual();
    }

    public void ToggleTouchScope() { if (IsLocal && health.CanAct && !ShopOpen && SecondarySelected) mobileAim = !mobileAim; }
    public void InspectWeapon() { if (IsLocal && health.CanAct && !ShopOpen && SecondarySelected && !Reloading && Time.time >= equipReadyAt) PlayClip("inspect"); }
    public void CloseLocker() { if(ShopOpen)SetShop(false); }
    void SetShop(bool open)
    {
        ShopOpen = open;
        mobileAim = false;
        Cursor.lockState = Application.isMobilePlatform || open || !health.CanAct ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open || !health.CanAct;
    }

    public void Select(bool secondary) => SelectSlot(secondary ? 2 : 1);
    public void CycleWeapon() => Select(!SecondarySelected);
    public void SelectSlot(int slot)
    {
        if (GameOverlay.BlockInput) return;
        if (slot < 1 || slot > 2 || !IsLocal || !health.CanAct || ShopOpen || Reloading) return;
        var solo = GetComponentInChildren<PistolRaycast>(true);var coop = GetComponentInChildren<CoOpPistolRaycast>(true);
        if(IsSpawned ? coop != null && coop.IsReloading : solo != null && solo.IsReloading)return;
        if(slot==2&&!Unlocked){Notice("Buy this weapon at the locker first.");return;}
        mobileAim=false;
        if(IsSpawned)SelectServerRpc(slot);else{soloSelected=slot!=1;}
    }
    [ServerRpc] void SelectServerRpc(int slot)
    {
        if(slot<1||slot>2||!health.CanAct||Reloading||slot==2&&!Unlocked)return;
        selected.Value=slot!=1;
    }

    public void Purchase(int item)
    {
        if (GameOverlay.BlockInput) return;
        if (!IsLocal) return;
        if (IsSpawned) PurchaseServerRpc(item); else PurchaseAuthoritative(item);
    }
    [ServerRpc] void PurchaseServerRpc(int item) { PurchaseAuthoritative(item); }
    void PurchaseAuthoritative(int item)
    {
        if (WaveManager.Instance == null || !WaveManager.Instance.SupplyAvailable || !health.CanAct) return;
        if (item < 0 || item > 2) return;
        int cost = item == 0 ? WeaponCost : item == 1 ? AmmoCost : UpgradeCost;
        if (Credits < cost || (item == 0 && Unlocked) || (item == 2 && DamageLevel >= SurvivalBalance.MaxUpgrades)) return;
        // Ammo purchases are for the secondary; pistol ammunition is replenished by waves.
        if (item == 1 && (!Unlocked || FennecReserve >= SurvivalBalance.FennecReserveCap)) return;
        int before = Credits;
        int receivedAmmo = Mathf.Min(SurvivalBalance.AmmoPack, SurvivalBalance.FennecReserveCap - FennecReserve);
        if (IsSpawned) credits.Value -= cost; else soloCredits -= cost;
        if (item == 0) { if (IsSpawned) unlocked.Value = true; else soloUnlocked = true; }
        if (item == 1) { if (IsSpawned) reserve.Value = Mathf.Min(SurvivalBalance.FennecReserveCap, FennecReserve + SurvivalBalance.AmmoPack); else soloReserve = Mathf.Min(SurvivalBalance.FennecReserveCap, FennecReserve + SurvivalBalance.AmmoPack); }
        if (item == 2) { if (IsSpawned) upgrades.Value++; else soloUpgrades++; }
        string received = item == 0 ? "Scoped Fennec purchased" : item == 1 ? $"Added {receivedAmmo} Fennec rounds" : $"Both guns upgraded to level {DamageLevel}";
        string receipt = $"{received}  |  Spent {cost} credits\nBalance: {before} - {cost} = {Credits} credits";
        if (IsSpawned) PurchaseReceiptClientRpc(receipt);
        else purchaseReceipt = receipt;
    }

    [ClientRpc]
    void PurchaseReceiptClientRpc(string receipt)
    {
        if (IsOwner) purchaseReceipt = receipt;
    }

    void DrawLockerRow(float x, float y, int item, string title, string detail, int price, string unavailable)
    {
        GUI.color = new Color(.065f, .09f, .11f);
        GUI.DrawTexture(new Rect(x, y, 856, 82), Texture2D.whiteTexture);
        GUI.color = Color.white;
        var heading = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
        var info = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
        GUI.Label(new Rect(x + 18, y + 8, 560, 32), title, heading);
        GUI.Label(new Rect(x + 18, y + 35, 560, 44), detail, info);
        string status = unavailable ?? (Credits < price ? $"Need {price - Credits} more credits" : $"Balance after: {Credits - price}");
        GUI.enabled = unavailable == null && Credits >= price;
        var buy = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
        if (GUI.Button(new Rect(x + 590, y + 10, 248, 48), unavailable ?? $"BUY - {price} CREDITS", buy)) Purchase(item);
        GUI.enabled = true;
        info.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(x + 580, y + 56, 270, 24), status, info);
    }

    void DrawLocker(float w, float h, WaveManager manager)
    {
        GUI.color = new Color(0, 0, 0, .8f);
        GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
        float x = (w - 900) / 2, y = (h - 550) / 2;
        GUI.color = new Color(.025f, .04f, .05f, 1);
        GUI.DrawTexture(new Rect(x, y, 900, 550), Texture2D.whiteTexture);
        GUI.color = Color.white;
        var title = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold };
        var text = new GUIStyle(GUI.skin.label) { fontSize = 20 };
        GUI.Label(new Rect(x + 22, y + 15, 420, 42), "WEAPON LOCKER", title);
        title.alignment = TextAnchor.MiddleRight;
        title.normal.textColor = new Color(.4f, .9f, .7f);
        GUI.Label(new Rect(x + 440, y + 15, 435, 42), $"YOUR CREDITS: {Credits}", title);
        GUI.Label(new Rect(x + 22, y + 62, 856, 30), $"Next wave in {Mathf.CeilToInt(manager.SupplySeconds)}s. Spend personal credits; your score is not reduced.", text);
        DrawLockerRow(x + 22, y + 108, 0, "SCOPED FENNEC", "Unlock the scoped gun. Includes 20 loaded + 20 reserve rounds.", WeaponCost, Unlocked ? "OWNED" : null);
        int amount = Mathf.Min(SurvivalBalance.AmmoPack, SurvivalBalance.FennecReserveCap - FennecReserve);
        DrawLockerRow(x + 22, y + 196, 1, "FENNEC AMMO", $"Adds {amount} reserve rounds. Reserve: {FennecReserve} / {SurvivalBalance.FennecReserveCap}. Pistol ammo is supplied each wave.", AmmoCost, !Unlocked ? "BUY FENNEC FIRST" : FennecReserve >= SurvivalBalance.FennecReserveCap ? "AMMO FULL" : null);
        DrawLockerRow(x + 22, y + 284, 2, $"UPGRADE BOTH GUNS  ({DamageLevel}/{SurvivalBalance.MaxUpgrades})", "Adds 10% base damage to both guns for this run.", UpgradeCost, DamageLevel >= SurvivalBalance.MaxUpgrades ? "FULLY UPGRADED" : null);
        text.wordWrap = true;
        text.normal.textColor = new Color(.4f, .9f, .7f);
        GUI.Label(new Rect(x + 22, y + 382, 856, 64), purchaseReceipt, text);
        var close = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
        if (GUI.Button(new Rect(x + 230, y + 450, 440, 54), "DONE / CLOSE LOCKER", close)) SetShop(false);
        text.normal.textColor = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(x + 22, y + 506, 856, 30), "Purchases last this run. The locker closes automatically when the next wave starts.", text);
    }

    public void FireSecondary()
    {
        if (GameOverlay.BlockInput) return;
        if (!IsLocal || !health.CanAct || ShopOpen || !SecondarySelected || Reloading || Time.time < nextShot || Time.time < equipReadyAt) return;
        if (Magazine == 0) { ReloadSecondary(); return; }
        nextShot = Time.time + ShotDelay;
        Ray ray = view.ViewportPointToRay(new Vector3(.5f,.5f));
        if (IsSpawned) FireServerRpc(ray.origin, ray.direction);
        else FireAuthoritative(ray.origin, ray.direction);
        PlayClip("fire");
    }
    [ServerRpc] void FireServerRpc(Vector3 origin, Vector3 direction)
    {
        if (Vector3.Distance(origin, transform.position) > 3f || direction.sqrMagnitude < .9f || direction.sqrMagnitude > 1.1f) return;
        FireAuthoritative(origin,direction);
    }
    void FireAuthoritative(Vector3 origin, Vector3 direction)
    {
        if (!health.CanAct || !Unlocked || !SecondarySelected || Reloading || Magazine <= 0 || Time.time < serverNextShot ||
            (WaveManager.Instance != null && WaveManager.Instance.SupplyAvailable)) return;
        serverNextShot = Time.time + ShotDelay * .95f;
        SetAmmo(Magazine - 1, Reserve);
        if (Physics.Raycast(origin,direction,out RaycastHit hit,150f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
        {
            if (IsSpawned) hit.collider.GetComponentInParent<CoOpZombieHealth>()?.TakeDamage(SurvivalBalance.FennecDamage * DamageMultiplier,OwnerClientId);
            else
            {
                var zombie = hit.collider.GetComponentInParent<ZombieHealth>();
                if (zombie != null && !zombie.IsDead) { zombie.TakeDamage(SurvivalBalance.FennecDamage * DamageMultiplier); PlayerHealthUI.Local?.ShowHit(); }
            }
        }
    }

    public void ReloadSecondary()
    {
        if (GameOverlay.BlockInput) return;
        if (!IsLocal || !health.CanAct || ShopOpen || !SecondarySelected || Reloading || Magazine >= Capacity || Reserve <= 0 || Time.time < equipReadyAt) return;
        reloadWasEmpty = Magazine == 0;
        if (IsSpawned) ReloadServerRpc(); else soloReloadEnd = Now + ReloadDuration;
        mobileAim = false;
    }
    [ServerRpc] void ReloadServerRpc()
    {
        if (health.CanAct && SecondarySelected && !Reloading && Magazine < Capacity && Reserve > 0)
            reloadEnd.Value = Now + ReloadDuration;
    }

    void Notice(string text) { notice = text; noticeUntil = Time.unscaledTime + 3f; }
    void UpdateVisual()
    {
        if (pistolVisual == null)
        {
            foreach(var t in view.GetComponentsInChildren<Transform>(true)) if (t.name == "Pistol_FP") { pistolVisual = t.gameObject; break; }
        }
        if (Unlocked && secondaryVisual == null)
        {
            var prefab = Resources.Load<GameObject>("Weapons/ScopedFennec");
            if (prefab != null)
            {
                secondaryVisual = Instantiate(prefab,view.transform,false);
                weaponAnimation = secondaryVisual.GetComponentInChildren<Animation>(true);
                secondaryRenderers = secondaryVisual.GetComponentsInChildren<Renderer>(true);
                // Bind the persistent assets explicitly: runtime AddClip registrations
                // alone did not survive the original prefab save.
                foreach (string name in new[] { "idle", "fire", "reload", "reload_empty", "draw_first", "inspect" })
                {
                    var clip = Resources.Load<AnimationClip>("Weapons/Fennec_" + name);
                    if (clip != null && weaponAnimation != null)
                    {
                        weaponAnimation.AddClip(clip, name);
                        weaponAnimation[name].wrapMode = name == "idle" ? WrapMode.Loop : WrapMode.Once;
                    }
                }
                PlayClip("idle");
            }
        }
        if (pistolVisual != null) pistolVisual.SetActive(!SecondarySelected);
        if (secondaryVisual != null)
        {
            secondaryVisual.SetActive(SecondarySelected && health.CanAct);
            foreach(var renderer in secondaryRenderers) renderer.enabled = !aiming;
        }
        if (SecondarySelected && !lastVisualSelection)
        {
            PlayClip("draw_first");
            equipReadyAt = Time.time + (weaponAnimation != null && weaponAnimation["draw_first"] != null ? weaponAnimation["draw_first"].length : 0f);
        }
        lastVisualSelection = SecondarySelected;
        if (SecondarySelected && Reloading && !wasReloading) PlayClip(reloadWasEmpty || Magazine == 0 ? "reload_empty" : "reload");
        wasReloading = Reloading;
        if (weaponAnimation != null && SecondarySelected && !weaponAnimation.isPlaying) PlayClip("idle");
    }
    void PlayClip(string clip)
    {
        if (weaponAnimation != null && weaponAnimation[clip] != null)
        {
            weaponAnimation[clip].time = 0f;
            weaponAnimation.Play(clip, PlayMode.StopAll);
        }
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        if (scopeMask != null) Destroy(scopeMask);
    }

    void OnGUI()
    {
        var manager = WaveManager.Instance;
        if (GameOverlay.IsOpen || !IsLocal || manager == null || !manager.RunActive || manager.RunEnded || health.IsDead) return;
        Matrix4x4 old = GUI.matrix;
        float scale = Mathf.Min(Screen.width/1280f,Screen.height/720f);
        float w=Screen.width/scale,h=Screen.height/scale;
        GUI.matrix = Matrix4x4.Scale(Vector3.one*scale);
        GUI.depth = aiming ? -10 : -30; // Keep health, ammo and hit feedback above the scope mask.
        var label = new GUIStyle(GUI.skin.label) { fontSize=19, alignment=TextAnchor.MiddleCenter };
        var button = new GUIStyle(GUI.skin.button) { fontSize=20 };
        if (aiming)
        {
            if (scopeMask == null)
            {
                scopeMask = new Texture2D(256,256,TextureFormat.RGBA32,false);
                var pixels = new Color[256*256];
                for(int y=0;y<256;y++) for(int x=0;x<256;x++)
                {
                    float r = Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(128,128));
                    pixels[y*256+x] = r > 123 ? (Application.isMobilePlatform ? Color.clear : Color.black) : r > 119 ? new Color(.15f,.2f,.2f,1) : Color.clear;
                }
                scopeMask.SetPixels(pixels);scopeMask.Apply();
                scopeMask.wrapMode=TextureWrapMode.Clamp;
            }
            float size=h*(Application.isMobilePlatform ? .60f : .85f),left=(w-size)/2,top=(h-size)/2;
            if (!Application.isMobilePlatform)
            {
            GUI.color=Color.black;
            GUI.DrawTexture(new Rect(0,0,w,top),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0,top+size,w,h),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0,top,left,size),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(left+size-1,top,w,size),Texture2D.whiteTexture);
            }
            // Transparent exterior on mobile: the round optic never masks the touch buttons.
            GUI.color=Color.white;GUI.DrawTexture(new Rect(left,top,size,size),scopeMask);
            GUI.color=Color.black;
            GUI.DrawTexture(new Rect(w/2-70,h/2,62,1),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(w/2+8,h/2,62,1),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(w/2,h/2-70,1,62),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(w/2,h/2+8,1,62),Texture2D.whiteTexture);
            GUI.color=Color.white;
            GUI.Label(new Rect(w/2-100,h/2+90,200,30),"3x OPTIC",label);
        }
        if (ShopOpen)
        {
            DrawLocker(w, h, manager);
        }
        else
        {
            GUI.Label(new Rect(w/2-280,h-36,560,28),$"{Credits} CREDITS  |  {WeaponName}  |  1 / 2 / Q SWITCH",label);
            if(manager.SupplyAvailable && GUI.Button(new Rect(w/2-190,175,380,42),$"SECURITY LOCKER (B) / {manager.SupplySeconds:0}s",button))SetShop(true);

        }
        if(!ShopOpen && Time.unscaledTime<noticeUntil)GUI.Label(new Rect(w/2-400,h*.65f,800,35),notice,label);
        GUI.matrix=old;
    }
}
