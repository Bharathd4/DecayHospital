
using UnityEngine;

public class MenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject introPanel;
    public GameObject overviewPanel;
    public GameObject modeSelectionPanel;
    public GameObject multiplayerPanel;

    [Header("Gameplay")]
    public GameObject player;
    public GameObject zombie;
    public WaveManager waveManager;
    public GameObject crosshair;

    [Header("Mobile Controls")]
    public GameObject mobileControls;
    public bool showMobileControlsInEditor = true;

    private void Start()
    {
        if (player != null) PlayerArrival.Configure(player.transform);
        // Keep the briefing and lobby in the same design space at every resolution.
        var menuCanvas = overviewPanel.GetComponentInParent<Canvas>();
        if (menuCanvas != null)
        {
            var scaler = menuCanvas.GetComponent<UnityEngine.UI.CanvasScaler>();
            if (scaler == null) scaler = menuCanvas.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;
        }
        foreach (var panel in new[] { overviewPanel, modeSelectionPanel, multiplayerPanel })
            Place((RectTransform)panel.transform, panel.transform.parent, Vector2.zero, Vector2.one);
        Camera menuCamera = new GameObject("Menu Background Camera").AddComponent<Camera>();
        menuCamera.transform.SetParent(transform, false);
        menuCamera.clearFlags = CameraClearFlags.SolidColor;
        menuCamera.backgroundColor = new Color(0.025f, 0.035f, 0.045f);
        menuCamera.cullingMask = 0;
        menuCamera.depth = -100;
        StyleBriefing();
        StyleModeAndLobby();
        introPanel.SetActive(true);
        overviewPanel.SetActive(false);
        modeSelectionPanel.SetActive(false);
        multiplayerPanel.SetActive(false);

        Time.timeScale = 0f;
        SetGameplayActive(false);
        SetMobileControls(false);
    }

    private static void Place(RectTransform rect, Transform parent, Vector2 min, Vector2 max)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    private void StyleBriefing()
    {
        if (overviewPanel == null) return;
        // Isolate the briefing from legacy parent transforms and clipping masks.
        var root = new GameObject("Briefing Canvas", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = root.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;
        overviewPanel.SetActive(false);
        overviewPanel = new GameObject("Survival Briefing", typeof(RectTransform));
        Place((RectTransform)overviewPanel.transform, root.transform, Vector2.zero, Vector2.one);
        // Replace the dense legacy paragraph, preserving existing button callbacks.
        foreach (var text in overviewPanel.GetComponentsInChildren<TMPro.TMP_Text>(true))
            if (text.GetComponentInParent<UnityEngine.UI.Button>() == null) text.gameObject.SetActive(false);
        var card = new GameObject("Briefing Backdrop", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        Place((RectTransform)card.transform, overviewPanel.transform, new Vector2(.04f,.025f), new Vector2(.96f,.975f));
        card.transform.SetAsLastSibling();
        var image = card.GetComponent<UnityEngine.UI.Image>();
        image.color = new Color(.018f,.028f,.038f,.99f);
        image.raycastTarget = false;

        var title = AddLabel(overviewPanel.transform, "SURVIVAL BRIEFING", new Vector2(.08f,.85f), new Vector2(.92f,.94f), 48);
        title.fontStyle = TMPro.FontStyles.Bold;
        var left = AddLabel(overviewPanel.transform, PlayerHealthUI.SurvivalRules, new Vector2(.07f,.27f), new Vector2(.49f,.82f), 32);
        var right = AddLabel(overviewPanel.transform, PlayerHealthUI.SupplyRules, new Vector2(.51f,.27f), new Vector2(.93f,.82f), 32);
        foreach (var body in new[] { left, right })
        {
            body.alignment = TMPro.TextAlignmentOptions.TopLeft;
            body.color = new Color(.96f,.97f,.98f);
            body.enableAutoSizing = true;
            body.fontSizeMin = 30; body.fontSizeMax = 32;
            body.lineSpacing = 3;
            body.overflowMode = TMPro.TextOverflowModes.Overflow;
        }
        var controls = AddLabel(overviewPanel.transform, PlayerHealthUI.ControlsText, new Vector2(.08f,.15f), new Vector2(.92f,.27f), 28);
        controls.color = Color.white;
        controls.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
        foreach (var control in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Include))
        {
            bool continueButton = false;
            for (int i = 0; i < control.onClick.GetPersistentEventCount(); i++)
                if (control.onClick.GetPersistentMethodName(i) == "ContinueToModeSelection") continueButton = true;
            if (!continueButton) continue;
            Place((RectTransform)control.transform, overviewPanel.transform, new Vector2(.35f,.05f), new Vector2(.65f,.12f));
            control.transform.SetAsLastSibling();
            if (control.image != null) control.image.color = new Color(1f,.72f,.28f);
            var label = control.GetComponentInChildren<UnityEngine.UI.Text>(true);
            if (label != null) { label.color = Color.black; label.fontSize = 32; label.alignment = TextAnchor.MiddleCenter; }
            var tmp = control.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (tmp != null) { tmp.color = Color.black; tmp.enableAutoSizing = false; tmp.fontSize = 32; }
            if (label != null) label.gameObject.SetActive(false);
            if (tmp != null) tmp.gameObject.SetActive(false);
            var caption = AddLabel(control.transform, "CONTINUE", Vector2.zero, Vector2.one, 32);
            caption.color = Color.black;
            caption.fontStyle = TMPro.FontStyles.Bold;
        }
    }

    private TMPro.TextMeshProUGUI AddLabel(Transform parent, string content, Vector2 min, Vector2 max, int size)
    {
        var obj = new GameObject("Menu Label", typeof(RectTransform), typeof(TMPro.TextMeshProUGUI));
        var text = obj.GetComponent<TMPro.TextMeshProUGUI>();
        Place(text.rectTransform, parent, min, max);
        var font = Resources.Load<TMPro.TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (font != null) text.font = font;
        text.text = content; text.fontSize = size; text.color = new Color(1f,.72f,.28f);
        text.alignment = TMPro.TextAlignmentOptions.Center; text.raycastTarget = false;
        return text;
    }

    private void MenuCard(GameObject panel)
    {
        var obj = new GameObject("Menu Backdrop", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        Place((RectTransform)obj.transform, panel.transform, new Vector2(.23f,.08f), new Vector2(.77f,.92f));
        var image = obj.GetComponent<UnityEngine.UI.Image>();
        image.color = new Color(.025f,.04f,.05f,.96f); image.raycastTarget = false;
    }

    private void StyleButton(UnityEngine.UI.Button button, GameObject panel, string label, Vector2 min, Vector2 max)
    {
        foreach (var old in button.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
            if (old != button.targetGraphic) old.enabled = false;
        Place((RectTransform)button.transform, panel.transform, min, max);
        button.transform.SetAsLastSibling();
        if (button.image != null) { button.image.sprite = null; button.image.color = new Color(.11f,.16f,.18f); }
        AddLabel(button.transform, label, new Vector2(.03f,.12f), new Vector2(.97f,.88f), 28);
    }

    private void StyleModeAndLobby()
    {
        MenuCard(modeSelectionPanel); MenuCard(multiplayerPanel);
        AddLabel(modeSelectionPanel.transform, "CHOOSE YOUR RUN", new Vector2(.26f,.74f), new Vector2(.74f,.86f), 42);
        AddLabel(modeSelectionPanel.transform, "Five waves. One hospital. Survive to clear it.", new Vector2(.26f,.61f), new Vector2(.74f,.71f), 24).color = Color.white;
        AddLabel(multiplayerPanel.transform, "CO-OP SURVIVAL", new Vector2(.26f,.77f), new Vector2(.74f,.87f), 42);
        AddLabel(multiplayerPanel.transform, "Create a room, or enter a friend's code to join.", new Vector2(.26f,.68f), new Vector2(.74f,.77f), 22).color = Color.white;
        foreach (var button in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Include))
        {
            for (int i=0;i<button.onClick.GetPersistentEventCount();i++)
            {
                string method=button.onClick.GetPersistentMethodName(i);
                if(method=="PlaySinglePlayer") StyleButton(button,modeSelectionPanel,"SOLO / SURVIVE ALONE",new Vector2(.29f,.42f),new Vector2(.71f,.56f));
                if(method=="OpenMultiplayer") StyleButton(button,modeSelectionPanel,"CO-OP / SURVIVE TOGETHER",new Vector2(.29f,.23f),new Vector2(.71f,.37f));
                if(method=="CreateRoom") StyleButton(button,multiplayerPanel,"CREATE ROOM",new Vector2(.28f,.57f),new Vector2(.49f,.65f));
                if(method=="JoinRoom") StyleButton(button,multiplayerPanel,"JOIN ROOM",new Vector2(.51f,.57f),new Vector2(.72f,.65f));
                if(method=="StartSurvival") StyleButton(button,multiplayerPanel,"START SURVIVAL / HOST",new Vector2(.28f,.23f),new Vector2(.72f,.32f));
            }
            var legacy = button.GetComponentInChildren<UnityEngine.UI.Text>(true);
            var tmp = button.GetComponentInChildren<TMPro.TMP_Text>(true);
            if ((legacy != null && legacy.text.Trim()=="BACK") || (tmp != null && tmp.text.Trim()=="BACK"))
            {
                StyleButton(button,multiplayerPanel,"BACK TO MODES",new Vector2(.28f,.11f),new Vector2(.72f,.19f));
                button.onClick.AddListener(BackFromMultiplayer);
            }
        }
        var lobby = multiplayerPanel.GetComponent<MultiplayerMenuController>();
        if(lobby != null)
        {
            Place(lobby.roomCodeInput.GetComponent<RectTransform>(),multiplayerPanel.transform,new Vector2(.28f,.44f),new Vector2(.72f,.52f));
            lobby.roomCodeInput.transform.SetAsLastSibling();
            Place(lobby.roomCodeText.rectTransform,multiplayerPanel.transform,new Vector2(.28f,.34f),new Vector2(.72f,.43f));
            lobby.roomCodeText.transform.SetAsLastSibling();
            lobby.roomCodeText.fontSize=26; lobby.roomCodeText.enableAutoSizing=true;
            lobby.roomCodeText.fontSizeMin=16;lobby.roomCodeText.fontSizeMax=26;
            lobby.roomCodeText.alignment=TMPro.TextAlignmentOptions.Center;
        }
    }

    private async void BackFromMultiplayer()
    {
        if (SessionManager.Instance != null) await SessionManager.Instance.LeaveGame();
        multiplayerPanel.SetActive(false); modeSelectionPanel.SetActive(true);
    }

    private void Update()
    {
        if (introPanel.activeSelf &&
            (Input.GetMouseButtonDown(0) ||
             Input.anyKeyDown ||
             Input.touchCount > 0))
        {
            ShowOverview();
        }
    }

    private void SetGameplayActive(bool active)
    {
        if (player != null) player.SetActive(active);
        if (zombie != null) zombie.SetActive(false); // Only WaveManager spawns counted enemies.
    }

    private void SetMobileControls(bool show)
    {
        if (mobileControls == null) return;

        bool platformAllowed =
            Application.isMobilePlatform ||
            (Application.isEditor && showMobileControlsInEditor);

        mobileControls.SetActive(false); // AndroidControls owns the touch layout.
    }

    public void ShowOverview()
    {
        introPanel.SetActive(false);
        overviewPanel.SetActive(true);
    }

    public void ContinueToModeSelection()
    {
        overviewPanel.SetActive(false);
        modeSelectionPanel.SetActive(true);
    }

    public void ShowModeSelection()
    {
        ShowOverview();
    }

    public void PlaySinglePlayer()
    {
        introPanel.SetActive(false);
        overviewPanel.SetActive(false);
        modeSelectionPanel.SetActive(false);
        multiplayerPanel.SetActive(false);

        Time.timeScale = 1f;
        if (player != null) PlayerArrival.Place(player.transform, -1);
        SetGameplayActive(true);

        if (crosshair != null) crosshair.SetActive(true);

        Door.OpenAllDoors();

        if (waveManager != null)
            waveManager.StartSoloWaves();

        SetMobileControls(true);

        Cursor.lockState = Application.isMobilePlatform ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenMultiplayer()
    {
        Time.timeScale = 1f;
        SetMobileControls(false);

        if (crosshair != null) crosshair.SetActive(false);

        modeSelectionPanel.SetActive(false);
        multiplayerPanel.SetActive(true);
        SetGameplayActive(false);
    }

    public void BackToIntro()
    {
        overviewPanel.SetActive(false);
        modeSelectionPanel.SetActive(false);
        multiplayerPanel.SetActive(false);
        introPanel.SetActive(true);

        SetMobileControls(false);
    }

    public void BackToMainMenu()
    {
        overviewPanel.SetActive(false);
        introPanel.SetActive(true);
    }

    public void ExitGameplayToMainMenu()
    {
        if (waveManager != null)
        {
            waveManager.ReturnToMainMenu();
            return;
        }
        Time.timeScale = 0f;

        if (waveManager != null)
            waveManager.StopAllCoroutines();

        SetGameplayActive(false);
        SetMobileControls(false);

        if (crosshair != null)
            crosshair.SetActive(false);

        multiplayerPanel.SetActive(false);
        modeSelectionPanel.SetActive(false);
        overviewPanel.SetActive(false);
        introPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
